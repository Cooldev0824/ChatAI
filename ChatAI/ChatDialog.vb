Imports System.Threading

Public Class ChatDialog
    Implements IDisposable

    Private ReadOnly client As ChatClient
    Private ReadOnly dialogContext As ChatContext
    Private ReadOnly useContext As Boolean

    ''' <summary>
    ''' Текущий контент диалога, если задан при создании диалога
    ''' </summary>
    Public ReadOnly Property Context As ChatContext
        Get
            Return dialogContext
        End Get
    End Property

    ''' <summary>
    ''' Диалог БЕЗ контекста
    ''' </summary>
    ''' <param name="Client">Объект клиента</param>
    Public Sub New(Client As ChatClient)
        Me.client = Client
        useContext = False
    End Sub

    ''' <summary>
    ''' Диалог С готовым контекстом
    ''' </summary>
    ''' <param name="Client">Объект клиента</param>
    ''' <param name="Context">Объект контекста, который может наполняться внешней средой</param>
    Public Sub New(Client As ChatClient, Context As ChatContext)
        Me.client = Client
        Me.dialogContext = Context
        Me.useContext = True
    End Sub

    ''' <summary>
    ''' Основной метод диалога
    ''' </summary>
    ''' <param name="userText">Промт пользователя</param>
    ''' <param name="ct">Токен отмены</param>
    ''' <returns>Объект ответа полученный от LLM</returns>
    Public Async Function Ask(UserText As String, Optional Ct As CancellationToken = Nothing) As Task(Of ChatMessage)
        Dim userMsg As New ChatMessage(ChatRole.User, UserText)

        If useContext Then
            dialogContext.Messages.Add(userMsg)
        End If

        Dim reqMessages As IEnumerable(Of ChatMessage)

        If useContext Then
            reqMessages = dialogContext.Messages
        Else
            reqMessages = New List(Of ChatMessage) From {userMsg}
        End If

        Dim assistantMsg = Await client.SendAsync(reqMessages, Ct)

        If useContext Then
            dialogContext.Messages.Add(assistantMsg)
        End If

        Return assistantMsg
    End Function


    ''' <summary>
    ''' Метод диалога позволяет запросить ответ по мере генерации результата с прикреплением изображения
    ''' </summary>
    ''' <param name="Image">Путь к файлу изображения</param>
    ''' <param name="UserText">Промт пользователя</param>
    ''' <returns>Объект ответа полученный от LLM</returns>
    Public Iterator Function AskStream(UserPromt As String, Image As ImageFilePath, Optional Ct As CancellationToken = Nothing) As IEnumerable(Of ChatMessage)
        Dim reqMsg As New ChatMessage(ChatRole.User, Nothing)

        reqMsg.ContentParts.Add(New ChatImagePart(FileToUrlBase64(Image.FilePath)))
        reqMsg.ContentParts.Add(New ChatTextPart(UserPromt))

        For Each resMsg In InternalAskStream(reqMsg, Ct)
            Yield resMsg
        Next
    End Function

    ''' <summary>
    ''' Метод диалога позволяет запросить ответ по мере генерации результата с прикреплением изображения
    ''' </summary>
    ''' <param name="Image">Изображение в формате Url Data</param>
    ''' <param name="UserText">Промт пользователя</param>
    ''' <returns>Объект ответа полученный от LLM</returns>
    Public Iterator Function AskStream(UserPromt As String, Image As ImageBase64, Optional Ct As CancellationToken = Nothing) As IEnumerable(Of ChatMessage)
        Dim reqMsg As New ChatMessage(ChatRole.User, Nothing)

        reqMsg.ContentParts.Add(New ChatImagePart(Image.ImageUrl))
        reqMsg.ContentParts.Add(New ChatTextPart(UserPromt))

        For Each resMsg In InternalAskStream(reqMsg, Ct)
            Yield resMsg
        Next
    End Function

    ''' <summary>
    ''' Метод диалога позволяет запросить ответ по мере генерации результата
    ''' </summary>
    ''' <param name="UserText">Промт пользователя</param>
    ''' <returns>Объект ответа полученный от LLM</returns>
    Public Iterator Function AskStream(UserPromt As String, Optional Ct As CancellationToken = Nothing) As IEnumerable(Of ChatMessage)
        Dim reqMsg As New ChatMessage(ChatRole.User, UserPromt)

        For Each resMsg In InternalAskStream(reqMsg, Ct)
            Yield resMsg
        Next
    End Function

    ''' <summary>
    ''' Метод диалога позволяет запросить ответ по мере генерации результата
    ''' </summary>
    Private Iterator Function InternalAskStream(UserMessage As ChatMessage, Optional Ct As CancellationToken = Nothing) As IEnumerable(Of ChatMessage)

        Dim reqMessages As IEnumerable(Of ChatMessage)

        ' 1. Сообщение пользователя кладём в контекст
        If useContext Then
            dialogContext.Messages.Add(UserMessage)
        End If

        ' 2. Сообщения, которые отправятся в модель
        If useContext Then
            reqMessages = dialogContext.Messages
        Else
            reqMessages = {UserMessage}
        End If

        ' 3. Последнее сообщение ассистента (для склейки и метаданных)
        Dim lastAssistantMessage As ChatMessage = Nothing

        ' 4. Читаем стрим от клиента
        For Each msg In client.SendStreamAsync(reqMessages, Ct)

            ' Если пришёл фрагмент ответа
            If Not String.IsNullOrEmpty(msg.Content) Then

                If useContext Then

                    ' Запоминаем последнее сообщение ассистента
                    If lastAssistantMessage Is Nothing Then
                        lastAssistantMessage = msg
                        dialogContext.Messages.Add(lastAssistantMessage)
                    Else
                        ' Продолжение ответа
                        lastAssistantMessage.Content &= msg.Content
                    End If
                End If

                ' Отдаём пользователю фрагмент
                Yield msg

                ' Если было обновление только метаданных, применим к последнему/текущему сообщению ассистента
            ElseIf msg.Metadata IsNot Nothing Then
                If lastAssistantMessage IsNot Nothing Then
                    lastAssistantMessage.Metadata = msg.Metadata
                End If

            End If
        Next
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose

    End Sub

End Class