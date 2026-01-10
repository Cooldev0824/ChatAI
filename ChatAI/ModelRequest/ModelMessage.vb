Imports System.Text.Json.Serialization

Friend Class ModelMessage

    <JsonPropertyName("role")>
    Public Property Role As String

    <JsonPropertyName("content")>
    Public Property Content As List(Of IContentPart)

End Class