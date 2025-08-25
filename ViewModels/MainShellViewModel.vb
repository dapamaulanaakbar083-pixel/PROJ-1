Imports CommunityToolkit.Mvvm.ComponentModel
Imports CommunityToolkit.Mvvm.Input
Imports System.Collections.ObjectModel

Partial Public Class MainShellViewModel
    Inherits ObservableObject

    Private ReadOnly _workspaceService As IWorkspaceService
    Private ReadOnly _viewService As IViewService
    Private ReadOnly _navigationService As INavigationService

    <ObservableProperty>
    Private _currentWorkspace As Workspace

    <ObservableProperty>
    Private _views As ObservableCollection(Of ViewInfo)

    <ObservableProperty>
    Private _favoriteViews As ObservableCollection(Of ViewInfo)

    <ObservableProperty>
    Private _recentViews As ObservableCollection(Of ViewInfo)

    <ObservableProperty>
    Private _isLoading As Boolean

    <ObservableProperty>
    Private _searchText As String

    Public Sub New(workspaceService As IWorkspaceService, viewService As IViewService, navigationService As INavigationService)
        _workspaceService = workspaceService
        _viewService = viewService
        _navigationService = navigationService
        
        Views = New ObservableCollection(Of ViewInfo)()
        FavoriteViews = New ObservableCollection(Of ViewInfo)()
        RecentViews = New ObservableCollection(Of ViewInfo)()

        Task.Run(Async Function() Await LoadDataAsync())
    End Sub

    <RelayCommand>
    Private Async Function LoadDataAsync() As Task
        IsLoading = True
        Try
            CurrentWorkspace = Await _workspaceService.GetCurrentWorkspaceAsync()
            If CurrentWorkspace IsNot Nothing Then
                Dim allViews = Await _viewService.GetViewsAsync(CurrentWorkspace.Id)
                Views.Clear()
                FavoriteViews.Clear()
                
                For Each view In allViews
                    Views.Add(view)
                    If view.IsFavorite Then
                        FavoriteViews.Add(view)
                    End If
                Next
            End If
        Finally
            IsLoading = False
        End Try
    End Function

    <RelayCommand>
    Private Async Function CreateNewViewAsync(viewType As ViewType) As Task
        If CurrentWorkspace IsNot Nothing Then
            Dim newView = Await _viewService.CreateViewAsync("", GetDefaultName(viewType), viewType)
            Views.Add(newView)
            Await NavigateToViewAsync(newView)
        End If
    End Function

    <RelayCommand>
    Private Async Function NavigateToViewAsync(view As ViewInfo) As Task
        If view IsNot Nothing Then
            Dim route = GetRouteForViewType(view.ViewType)
            Await _navigationService.NavigateToAsync(route, New Dictionary(Of String, Object) From {{"viewId", view.Id}})
        End If
    End Function

    <RelayCommand>
    Private Async Function ToggleFavoriteAsync(view As ViewInfo) As Task
        If view IsNot Nothing Then
            Await _viewService.ToggleFavoriteAsync(view.Id)
            If view.IsFavorite Then
                If Not FavoriteViews.Contains(view) Then
                    FavoriteViews.Add(view)
                End If
            Else
                FavoriteViews.Remove(view)
            End If
        End If
    End Function

    <RelayCommand>
    Private Async Function DeleteViewAsync(view As ViewInfo) As Task
        If view IsNot Nothing Then
            Await _viewService.DeleteViewAsync(view.Id)
            Views.Remove(view)
            FavoriteViews.Remove(view)
        End If
    End Function

    <RelayCommand>
    Private Async Function SearchViewsAsync() As Task
        If String.IsNullOrWhiteSpace(SearchText) Then
            Await LoadDataAsync()
            Return
        End If

        Dim filteredViews = Views.Where(Function(v) v.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList()
        Views.Clear()
        For Each view In filteredViews
            Views.Add(view)
        Next
    End Function

    Private Function GetDefaultName(viewType As ViewType) As String
        Select Case viewType
            Case ViewType.Document
                Return "Untitled Document"
            Case ViewType.Grid
                Return "Untitled Grid"
            Case ViewType.Board
                Return "Untitled Board"
            Case ViewType.Calendar
                Return "Untitled Calendar"
            Case ViewType.Chat
                Return "New Chat"
            Case Else
                Return "Untitled"
        End Select
    End Function

    Private Function GetRouteForViewType(viewType As ViewType) As String
        Select Case viewType
            Case ViewType.Document
                Return "document"
            Case ViewType.Grid
                Return "grid"
            Case ViewType.Board
                Return "board"
            Case ViewType.Calendar
                Return "calendar"
            Case ViewType.Chat
                Return "chat"
            Case Else
                Return "document"
        End Select
    End Function
End Class