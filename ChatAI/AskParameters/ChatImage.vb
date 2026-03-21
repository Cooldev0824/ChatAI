Imports System.IO

Public Class ChatImage

    Private ReadOnly imageData As String

    Public ReadOnly Property ImageDataUrl As String
        Get
            Return imageData
        End Get
    End Property

    Public Sub New(FileStream As Stream, Extension As ImageFileExtension)
        Me.imageData = GetDataUrlFromByteArray(GetByteArrayFromStream(FileStream), Extension)
    End Sub

    Public Sub New(FileBody As Byte(), Extension As ImageFileExtension)
        Me.imageData = GetDataUrlFromByteArray(FileBody, Extension)
    End Sub

    Private Function GetByteArrayFromStream(input As Stream) As Byte()
        Using memoryStream As New MemoryStream()
            input.CopyTo(memoryStream)
            Return memoryStream.ToArray()
        End Using
    End Function

    Private Function GetDataUrlFromByteArray(ByRef bytes() As Byte, Extension As ImageFileExtension) As String
        Dim mimeType As String

        Select Case Extension
            Case ImageFileExtension.Png
                mimeType = "image/png"
            Case ImageFileExtension.Jpeg
                mimeType = "image/jpeg"
            Case ImageFileExtension.Gif
                mimeType = "image/gif"
            Case Else
                mimeType = "application/octet-stream"
        End Select

        Dim base64 As String = Convert.ToBase64String(bytes)

        Return $"data:{mimeType};base64,{base64}"
    End Function

End Class

Public Enum ImageFileExtension
    Jpeg
    Png
    Gif
End Enum

