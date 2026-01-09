Option Strict Off
Imports ChatAI

Public Class Program

    Private Shared clientOptions As New ChatClientOptions() With {
                        .BaseUrl = New Uri("http://localhost:8099/"),
                        .Model = "AI",
                        .ApiKey = ""
                    }

    Public Shared Sub Main()
        MainAsync.GetAwaiter().GetResult()
        Console.ReadLine()
    End Sub

    Public Shared Async Function MainAsync() As Task
        Dim chat As New ChatClient(clientOptions)

        Using context As New ChatContext()
            Using dialog As New ChatDialog(chat, context)

                Do While True
                    Console.WriteLine()
                    Console.Write("Пользователь: ")

                    Dim question = Console.ReadLine()
                    If question = "exit" Then Exit Do

                    Try
                        'Dim answer = Await dialog.Ask(question)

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

    End Function

End Class