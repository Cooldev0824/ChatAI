Imports System.Text.Json.Serialization

Friend Class ModelRequestMessage

    <JsonPropertyName("role")>
    Public Property Role As String

    <JsonPropertyName("content")>
    Public Property Content As String

End Class