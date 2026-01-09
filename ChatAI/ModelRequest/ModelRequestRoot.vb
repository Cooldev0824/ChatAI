Imports System.Text.Json.Serialization

Friend Class ModelRequestRoot

    <JsonPropertyName("model")>
    Public Property Model As String

    <JsonPropertyName("stream")>
    Public Property Stream As Boolean

    <JsonPropertyName("messages")>
    Public Property Messages As IEnumerable(Of ModelRequestMessage)

    <JsonPropertyName("temperature")>
    Public Property Temperature As Double?

    <JsonPropertyName("top_k")>
    Public Property TopK As Integer?

    <JsonPropertyName("top_p")>
    Public Property TopP As Double?

    <JsonPropertyName("repeat_penalty")>
    Public Property RepeatPenalty As Double?

    <JsonPropertyName("n_predict")>
    Public Property MaxTokens As Integer?

    <JsonPropertyName("seed")>
    Public Property Seed As Integer?

End Class