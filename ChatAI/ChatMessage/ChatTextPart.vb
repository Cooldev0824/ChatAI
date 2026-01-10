Imports System.Text.Json.Serialization

Public Class ChatTextPart
    Implements IContentPart

    Public Sub New(Text As String)
        Me.Text = Text
    End Sub

    <JsonPropertyName("text")>
    Public Property Text As String

    <JsonPropertyName("type")>
    Public ReadOnly Property Type As String Implements IContentPart.Type
        Get
            Return "text"
        End Get
    End Property

End Class