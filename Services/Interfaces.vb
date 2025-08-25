Public Interface IWorkspaceService
    Function GetWorkspacesAsync() As Task(Of List(Of Workspace))
    Function CreateWorkspaceAsync(name As String) As Task(Of Workspace)
    Function UpdateWorkspaceAsync(workspace As Workspace) As Task(Of Boolean)
    Function DeleteWorkspaceAsync(workspaceId As String) As Task(Of Boolean)
    Function GetCurrentWorkspaceAsync() As Task(Of Workspace)
    Function SetCurrentWorkspaceAsync(workspaceId As String) As Task(Of Boolean)
End Interface

Public Interface IViewService
    Function GetViewsAsync(workspaceId As String) As Task(Of List(Of ViewInfo))
    Function CreateViewAsync(parentId As String, name As String, viewType As ViewType) As Task(Of ViewInfo)
    Function UpdateViewAsync(view As ViewInfo) As Task(Of Boolean)
    Function DeleteViewAsync(viewId As String) As Task(Of Boolean)
    Function GetViewAsync(viewId As String) As Task(Of ViewInfo)
    Function ToggleFavoriteAsync(viewId As String) As Task(Of Boolean)
End Interface

Public Interface INavigationService
    Function NavigateToAsync(route As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As Task
    Function GoBackAsync() As Task
    Property CurrentRoute As String
End Interface

Public Interface IThemeService
    Property CurrentTheme As String
    Function GetAvailableThemesAsync() As Task(Of List(Of String))
    Function SetThemeAsync(themeName As String) As Task(Of Boolean)
End Interface