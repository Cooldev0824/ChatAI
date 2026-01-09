Public Class ChatMessage

    Public Property Id As Guid

    Public Property Role As ChatRole

    Public Property Content As String

    Public Property Timestamp As Date

    Public Property Metadata As ChatMetadata

    Public Sub New(role As ChatRole, content As String)
        Me.New(Guid.NewGuid(), Date.UtcNow, role, content)
    End Sub

    Public Sub New(Id As Guid, Timestamp As Date, role As ChatRole, content As String)
        Me.Role = role
        Me.Content = content
        Me.Id = Id
        Me.Timestamp = Timestamp
        Me.Metadata = New ChatMetadata()
    End Sub

End Class
