Imports System.Text.Json.Serialization

Public Class ChatImageUrl

    Public Sub New(Url As String)
        Me.Url = Url
    End Sub

    <JsonPropertyName("url")>
    Public ReadOnly Property Url As String

End Class