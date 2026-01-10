Imports System.Text.Json.Serialization

<JsonDerivedType(GetType(ChatImagePart))>
<JsonDerivedType(GetType(ChatTextPart))>
Public Interface IContentPart

    ReadOnly Property Type As String

End Interface