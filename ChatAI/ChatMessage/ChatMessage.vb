Public Class ChatMessage

    Public Property Id As Guid

    Public Property Role As ChatRole

    Public Property Timestamp As Date

    Public Property Metadata As ChatMetadata

    Protected Friend Property ContentParts As List(Of IContentPart)

    Public Property Content As String
        Get
            Return ContentParts.OfType(Of ChatTextPart)().FirstOrDefault()?.Text
        End Get
        Set(value As String)
            Dim textPart = ContentParts.OfType(Of ChatTextPart)().FirstOrDefault()

            If textPart Is Nothing Then
                ContentParts.Add(New ChatTextPart(value))
            Else
                textPart.Text = value
            End If
        End Set
    End Property

    Public Sub New(Role As ChatRole, Content As String)
        Me.New(Guid.NewGuid(), Date.UtcNow, Role, Content)
    End Sub

    Public Sub New(Id As Guid, Timestamp As Date, Role As ChatRole, Content As String)
        Me.Id = Id
        Me.Timestamp = Timestamp
        Me.Role = Role
        Me.Metadata = New ChatMetadata()
        Me.ContentParts = New List(Of IContentPart)

        If Not String.IsNullOrEmpty(Content) Then
            Me.ContentParts.Add(New ChatTextPart(Content))
        End If
    End Sub

End Class
