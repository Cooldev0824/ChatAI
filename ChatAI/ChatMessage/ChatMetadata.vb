
Public Class ChatMetadata

    Friend Sub New()
    End Sub

    ' Streaming

    Public ReadOnly Property IsFirstFragment As Boolean
        Get
            Return FragmentIndex = 0
        End Get
    End Property

    Public Property FragmentIndex As Integer

    ' Completion info

    Public Property FinishReason As String  ' "stop", "length", "cancelled", и т.д.

    ' Timing / performance 

    Public Property PromptTokenCount As Integer?
    Public Property CompletionTokenCount As Integer?

    Public Property PromptDurationMs As Double?
    Public Property CompletionDurationMs As Double?

    Public Property PromptTokensPerSecond As Double?
    Public Property CompletionTokensPerSecond As Double?

    ' Provider / request info

    Public Property Model As String
    Public Property RequestId As String

End Class