Public Class ChatContext
    Implements IDisposable

    Private ReadOnly messageList As New List(Of ChatMessage)

    Public ReadOnly Property Messages As List(Of ChatMessage)
        Get
            Return messageList
        End Get
    End Property

    Public Sub Dispose() Implements IDisposable.Dispose

    End Sub

End Class