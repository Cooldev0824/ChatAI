''' <summary>
''' Параметры клиента для подключения к LLM
''' </summary>
Public Class ChatClientOptions

    ''' <summary>
    ''' Базовый URL API модели (например: http://localhost:8080/v1/).
    ''' </summary>
    Public Property BaseUrl As Uri

    ''' <summary>
    ''' Идентификатор модели.
    ''' Для локальных серверов может быть произвольным именем.
    ''' </summary>
    Public Property Model As String

    ''' <summary>
    ''' Ключ авторизации API (если требуется сервером).
    ''' Для локальных серверов может быть пустым.
    ''' </summary>
    Public Property ApiKey As String

End Class