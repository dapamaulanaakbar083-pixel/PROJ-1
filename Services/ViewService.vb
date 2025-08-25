Public Class ViewService
    Implements IViewService

    Private ReadOnly _workspaceService As IWorkspaceService

    Public Sub New(workspaceService As IWorkspaceService)
        _workspaceService = workspaceService
    End Sub

    Public Async Function GetViewsAsync(workspaceId As String) As Task(Of List(Of ViewInfo)) Implements IViewService.GetViewsAsync
        Dim workspaces = Await _workspaceService.GetWorkspacesAsync()
        Dim workspace = workspaces.FirstOrDefault(Function(w) w.Id = workspaceId)
        Return If(workspace?.Views, New List(Of ViewInfo)())
    End Function

    Public Async Function CreateViewAsync(parentId As String, name As String, viewType As ViewType) As Task(Of ViewInfo) Implements IViewService.CreateViewAsync
        Dim newView = New ViewInfo() With {
            .Name = name,
            .ViewType = viewType,
            .ParentId = parentId,
            .Icon = GetDefaultIcon(viewType)
        }

        Dim currentWorkspace = Await _workspaceService.GetCurrentWorkspaceAsync()
        If currentWorkspace IsNot Nothing Then
            If String.IsNullOrEmpty(parentId) Then
                currentWorkspace.Views.Add(newView)
            Else
                Dim parentView = FindViewById(currentWorkspace.Views, parentId)
                If parentView IsNot Nothing Then
                    parentView.Children.Add(newView)
                End If
            End If
        End If

        Return newView
    End Function

    Public Async Function UpdateViewAsync(view As ViewInfo) As Task(Of Boolean) Implements IViewService.UpdateViewAsync
        Await Task.Delay(1)
        Dim currentWorkspace = Await _workspaceService.GetCurrentWorkspaceAsync()
        If currentWorkspace IsNot Nothing Then
            Dim existingView = FindViewById(currentWorkspace.Views, view.Id)
            If existingView IsNot Nothing Then
                existingView.Name = view.Name
                existingView.Icon = view.Icon
                existingView.UpdatedAt = DateTime.Now
                Return True
            End If
        End If
        Return False
    End Function

    Public Async Function DeleteViewAsync(viewId As String) As Task(Of Boolean) Implements IViewService.DeleteViewAsync
        Await Task.Delay(1)
        Dim currentWorkspace = Await _workspaceService.GetCurrentWorkspaceAsync()
        If currentWorkspace IsNot Nothing Then
            Return RemoveViewById(currentWorkspace.Views, viewId)
        End If
        Return False
    End Function

    Public Async Function GetViewAsync(viewId As String) As Task(Of ViewInfo) Implements IViewService.GetViewAsync
        Await Task.Delay(1)
        Dim currentWorkspace = Await _workspaceService.GetCurrentWorkspaceAsync()
        If currentWorkspace IsNot Nothing Then
            Return FindViewById(currentWorkspace.Views, viewId)
        End If
        Return Nothing
    End Function

    Public Async Function ToggleFavoriteAsync(viewId As String) As Task(Of Boolean) Implements IViewService.ToggleFavoriteAsync
        Await Task.Delay(1)
        Dim currentWorkspace = Await _workspaceService.GetCurrentWorkspaceAsync()
        If currentWorkspace IsNot Nothing Then
            Dim view = FindViewById(currentWorkspace.Views, viewId)
            If view IsNot Nothing Then
                view.IsFavorite = Not view.IsFavorite
                Return True
            End If
        End If
        Return False
    End Function

    Private Function FindViewById(views As List(Of ViewInfo), viewId As String) As ViewInfo
        For Each view In views
            If view.Id = viewId Then
                Return view
            End If
            Dim childResult = FindViewById(view.Children, viewId)
            If childResult IsNot Nothing Then
                Return childResult
            End If
        Next
        Return Nothing
    End Function

    Private Function RemoveViewById(views As List(Of ViewInfo), viewId As String) As Boolean
        For i = 0 To views.Count - 1
            If views(i).Id = viewId Then
                views.RemoveAt(i)
                Return True
            End If
            If RemoveViewById(views(i).Children, viewId) Then
                Return True
            End If
        Next
        Return False
    End Function

    Private Function GetDefaultIcon(viewType As ViewType) As String
        Select Case viewType
            Case ViewType.Document
                Return "📄"
            Case ViewType.Grid
                Return "📊"
            Case ViewType.Board
                Return "📋"
            Case ViewType.Calendar
                Return "📅"
            Case ViewType.Chat
                Return "💬"
            Case Else
                Return "📄"
        End Select
    End Function
End Class