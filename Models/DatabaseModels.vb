Public Enum FieldType
    Text
    Number
    [Date]
    [Select]
    MultiSelect
    Checkbox
    URL
    Email
    Phone
    File
End Enum

Public Class DatabaseField
    Public Property Id As String
    Public Property Name As String
    Public Property FieldType As FieldType
    Public Property Options As List(Of String)
    Public Property IsRequired As Boolean
    Public Property IsPrimary As Boolean
    Public Property Width As Double

    Public Sub New()
        Id = Guid.NewGuid().ToString()
        Options = New List(Of String)()
        Width = 150
    End Sub
End Class

Public Class DatabaseRow
    Public Property Id As String
    Public Property Values As Dictionary(Of String, Object)
    Public Property CreatedAt As DateTime
    Public Property UpdatedAt As DateTime

    Public Sub New()
        Id = Guid.NewGuid().ToString()
        Values = New Dictionary(Of String, Object)()
        CreatedAt = DateTime.Now
        UpdatedAt = DateTime.Now
    End Sub
End Class

Public Class DatabaseData
    Public Property Id As String
    Public Property Name As String
    Public Property Fields As List(Of DatabaseField)
    Public Property Rows As List(Of DatabaseRow)
    Public Property ViewId As String

    Public Sub New()
        Id = Guid.NewGuid().ToString()
        Fields = New List(Of DatabaseField)()
        Rows = New List(Of DatabaseRow)()
    End Sub
End Class

Public Class DatabaseFilter
    Public Property FieldId As String
    Public Property Condition As String
    Public Property Value As Object
End Class

Public Class DatabaseSort
    Public Property FieldId As String
    Public Property IsAscending As Boolean
End Class