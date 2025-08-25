Public Enum ViewType
    Document
    Grid
    Board
    Calendar
    Chat
End Enum

Public Class ViewInfo
    Public Property Id As String
    Public Property Name As String
    Public Property ViewType As ViewType
    Public Property ParentId As String
    Public Property Icon As String
    Public Property IsFavorite As Boolean
    Public Property CreatedAt As DateTime
    Public Property UpdatedAt As DateTime
    Public Property Children As List(Of ViewInfo)

    Public Sub New()
        Children = New List(Of ViewInfo)()
        Id = Guid.NewGuid().ToString()
        CreatedAt = DateTime.Now
        UpdatedAt = DateTime.Now
    End Sub
End Class

Public Class Workspace
    Public Property Id As String
    Public Property Name As String
    Public Property Icon As String
    Public Property Views As List(Of ViewInfo)
    Public Property CreatedAt As DateTime

    Public Sub New()
        Views = New List(Of ViewInfo)()
        Id = Guid.NewGuid().ToString()
        CreatedAt = DateTime.Now
    End Sub
End Class

Public Class UserProfile
    Public Property Id As String
    Public Property Name As String
    Public Property Email As String
    Public Property Avatar As String
    Public Property Workspaces As List(Of Workspace)
    Public Property CurrentWorkspaceId As String

    Public Sub New()
        Workspaces = New List(Of Workspace)()
        Id = Guid.NewGuid().ToString()
    End Sub
End Class