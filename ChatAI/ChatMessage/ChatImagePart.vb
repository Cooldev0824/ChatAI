Imports System.Text.Json.Serialization

Public Class ChatImagePart
    Implements IContentPart

    Public Sub New(Url As String)
        Me.ImageUrl = New ChatImageUrl(Url)
    End Sub

    <JsonPropertyName("image_url")>
    Public Property ImageUrl As ChatImageUrl

    <JsonPropertyName("type")>
    Public ReadOnly Property Type As String Implements IContentPart.Type
        Get
            Return "image_url"
        End Get
    End Property

End Class