Option Strict Off
Imports System.Text
Imports ChatAI
Imports SixLabors.ImageSharp.Formats.Png
Imports SixLabors.ImageSharp.Processing

Public Class Program

    Private Shared clientOptions As New ChatClientOptions() With {
                        .BaseUrl = New Uri("http://localhost:8099/"),
                        .Model = "AI",
                        .ApiKey = ""
                    }

    Public Shared Sub Main()
        'MainAsync.GetAwaiter().GetResult()
        GetImageDescription()
        Console.ReadLine()
    End Sub

    Public Shared Async Function MainAsync() As Task
        Using chat As New ChatClient(clientOptions)
            Using context As New ChatContext()
                Using dialog As New ChatDialog(chat, context)

                    Do While True
                        Console.WriteLine()
                        Console.Write("Пользователь: ")

                        Dim question = Console.ReadLine()
                        If question = "exit" Then Exit Do

                        Try
                            ' Только текст
                            'Dim answer = Await dialog.Ask(question)

                            ' Произвольный вопрос
                            For Each answer In dialog.AskStream(question)
                                If answer.Metadata.IsFirstFragment Then
                                    Console.Write("Ответ модели: " & answer.Content)
                                Else
                                    Console.Write(answer.Content)
                                End If
                            Next

                            'Console.WriteLine("Ответ модели: " & answer.Content)
                            Console.WriteLine()

                        Catch ex As OperationCanceledException
                            Console.WriteLine("Запрос отменён")

                        End Try
                    Loop

                End Using
            End Using
        End Using
    End Function


    Public Shared Sub GetImageDescription()
        Dim preparedImage = PrepareImageForModel("D:\IMG-20260130-WA0014.jpg", 400)
        Dim isFirstMessageImage As Boolean = True

        Using chat As New ChatClient(clientOptions)
            Using context As New ChatContext()
                context.Messages.Add(New ChatMessage(ChatRole.System, "Отвечай только то, что спрашивают. Без лишних пояснений. Говори прямо и без лишней информации"))

                Using dialog As New ChatDialog(chat, context)
                    Try
                        Do While True
                            Console.Write("Пользователь: ")
                            Dim question As String = ""

                            If isFirstMessageImage Then
                                question = "Что изображено на фотографии."
                                Console.WriteLine(question)
                                isFirstMessageImage = False
                            Else
                                question = Console.ReadLine()
                            End If

                            If question = "exit" Then
                                Exit Do
                            End If

                            For Each answer In dialog.AskStream(question, New ImageBase64(preparedImage))
                                If answer.Metadata.IsFirstFragment Then
                                    Console.Write("Ответ модели: " & answer.Content)
                                Else
                                    Console.Write(answer.Content)
                                End If
                            Next

                            Console.WriteLine()
                        Loop
                    Catch ex As OperationCanceledException
                        Console.WriteLine("Запрос отменён")

                    End Try
                End Using
            End Using
        End Using
    End Sub

End Class