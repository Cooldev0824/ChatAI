Imports System.IO

Friend Module ChatHelper

    Friend Function FileToUrlBase64(FilePath As String) As String

        ' Получаем расширение файла
        Dim ext As String = IO.Path.GetExtension(FilePath).ToLowerInvariant()
        Dim mimeType As String

        ' Определяем MIME по расширению
        Select Case ext
            Case ".png"
                mimeType = "image/png"
            Case ".jpg", ".jpeg"
                mimeType = "image/jpeg"
            Case ".gif"
                mimeType = "image/gif"
            Case ".bmp"
                mimeType = "image/bmp"
            Case ".webp"
                mimeType = "image/webp"
            Case Else
                mimeType = "application/octet-stream"
        End Select

        Dim bytes As Byte() = File.ReadAllBytes(FilePath)
        Dim base64 As String = Convert.ToBase64String(bytes)

        Return $"data:{mimeType};base64,{base64}"
    End Function

End Module
