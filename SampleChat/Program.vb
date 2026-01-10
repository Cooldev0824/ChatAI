Option Strict Off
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

        Dim preparedImage = PrepareImageForModel("D:\PXL_20250902_072717651.jpg", 450)

        Using dialog As New ChatDialog(New ChatClient(clientOptions))
            Try
                For Each answer In dialog.AskStream("Напиши, что изображено на фотографии", New ImageBase64(preparedImage))
                    If answer.Metadata.IsFirstFragment Then
                        Console.Write("Ответ модели: " & answer.Content)
                    Else
                        Console.Write(answer.Content)
                    End If
                Next

            Catch ex As OperationCanceledException
                Console.WriteLine("Запрос отменён")

            End Try
        End Using
    End Sub

End Class