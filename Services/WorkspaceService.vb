Imports System.Text.Json

Public Class WorkspaceService
    Implements IWorkspaceService

    Private ReadOnly _workspaces As List(Of Workspace)
    Private _currentWorkspaceId As String

    Public Sub New()
        _workspaces = New List(Of Workspace)()
        InitializeDefaultWorkspace()
    End Sub

    Private Sub InitializeDefaultWorkspace()
        Dim defaultWorkspace = New Workspace() With {
            .Name = "Personal Workspace",
            .Icon = "🏠"
        }

        ' Add some default views
        defaultWorkspace.Views.Add(New ViewInfo() With {
            .Name = "Getting Started",
            .ViewType = ViewType.Document,
            .Icon = "📄"
        })

        defaultWorkspace.Views.Add(New ViewInfo() With {
            .Name = "My Tasks",
            .ViewType = ViewType.Grid,
            .Icon = "📊"
        })

        defaultWorkspace.Views.Add(New ViewInfo() With {
            .Name = "Project Board",
            .ViewType = ViewType.Board,
            .Icon = "📋"
        })

        _workspaces.Add(defaultWorkspace)
        _currentWorkspaceId = defaultWorkspace.Id
    End Sub

    Public Async Function GetWorkspacesAsync() As Task(Of List(Of Workspace)) Implements IWorkspaceService.GetWorkspacesAsync
        Await Task.Delay(1) ' Simulate async operation
        Return _workspaces.ToList()
    End Function

    Public Async Function CreateWorkspaceAsync(name As String) As Task(Of Workspace) Implements IWorkspaceService.CreateWorkspaceAsync
        Await Task.Delay(1)
        Dim workspace = New Workspace() With {
            .Name = name,
            .Icon = "🏢"
        }
        _workspaces.Add(workspace)
        Return workspace
    End Function

    Public Async Function UpdateWorkspaceAsync(workspace As Workspace) As Task(Of Boolean) Implements IWorkspaceService.UpdateWorkspaceAsync
        Await Task.Delay(1)
        Dim existing = _workspaces.FirstOrDefault(Function(w) w.Id = workspace.Id)
        If existing IsNot Nothing Then
            existing.Name = workspace.Name
            existing.Icon = workspace.Icon
            Return True
        End If
        Return False
    End Function

    Public Async Function DeleteWorkspaceAsync(workspaceId As String) As Task(Of Boolean) Implements IWorkspaceService.DeleteWorkspaceAsync
        Await Task.Delay(1)
        Dim workspace = _workspaces.FirstOrDefault(Function(w) w.Id = workspaceId)
        If workspace IsNot Nothing Then
            _workspaces.Remove(workspace)
            Return True
        End If
        Return False
    End Function

    Public Async Function GetCurrentWorkspaceAsync() As Task(Of Workspace) Implements IWorkspaceService.GetCurrentWorkspaceAsync
        Await Task.Delay(1)
        Return _workspaces.FirstOrDefault(Function(w) w.Id = _currentWorkspaceId)
    End Function

    Public Async Function SetCurrentWorkspaceAsync(workspaceId As String) As Task(Of Boolean) Implements IWorkspaceService.SetCurrentWorkspaceAsync
        Await Task.Delay(1)
        If _workspaces.Any(Function(w) w.Id = workspaceId) Then
            _currentWorkspaceId = workspaceId
            Return True
        End If
        Return False
    End Function
End Class