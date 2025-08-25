Imports CommunityToolkit.Mvvm.ComponentModel
Imports CommunityToolkit.Mvvm.Input
Imports System.Collections.ObjectModel

Public Class BoardColumn
    Public Property Id As String
    Public Property Name As String
    Public Property Cards As ObservableCollection(Of BoardCard)
    Public Property Color As String
    Public Property Limit As Integer?

    Public Sub New()
        Id = Guid.NewGuid().ToString()
        Cards = New ObservableCollection(Of BoardCard)()
        Color = "#E3F2FD"
    End Sub
End Class

Public Class BoardCard
    Public Property Id As String
    Public Property Title As String
    Public Property Description As String
    Public Property Priority As String
    Public Property DueDate As DateTime?
    Public Property Tags As List(Of String)
    Public Property ColumnId As String
    Public Property AssignedTo As String
    Public Property CreatedAt As DateTime
    Public Property UpdatedAt As DateTime

    Public Sub New()
        Id = Guid.NewGuid().ToString()
        Tags = New List(Of String)()
        CreatedAt = DateTime.Now
        UpdatedAt = DateTime.Now
    End Sub
End Class

Partial Public Class BoardViewModel
    Inherits ObservableObject

    Private ReadOnly _viewService As IViewService

    <ObservableProperty>
    Private _currentView As ViewInfo

    <ObservableProperty>
    Private _columns As ObservableCollection(Of BoardColumn)

    <ObservableProperty>
    Private _selectedCard As BoardCard

    <ObservableProperty>
    Private _isAddingColumn As Boolean

    <ObservableProperty>
    Private _isAddingCard As Boolean

    <ObservableProperty>
    Private _newColumnName As String

    <ObservableProperty>
    Private _newCardTitle As String

    <ObservableProperty>
    Private _newCardDescription As String

    <ObservableProperty>
    Private _selectedColumn As BoardColumn

    <ObservableProperty>
    Private _searchText As String

    <ObservableProperty>
    Private _filteredCards As ObservableCollection(Of BoardCard)

    Public Sub New(viewService As IViewService)
        _viewService = viewService
        Columns = New ObservableCollection(Of BoardColumn)()
        FilteredCards = New ObservableCollection(Of BoardCard)()
    End Sub

    <RelayCommand>
    Private Sub AddColumn()
        If Not String.IsNullOrWhiteSpace(NewColumnName) Then
            Dim newColumn = New BoardColumn() With {
                .Name = NewColumnName
            }
            Columns.Add(newColumn)
            NewColumnName = ""
            IsAddingColumn = False
        End If
    End Sub

    <RelayCommand>
    Private Sub RemoveColumn(column As BoardColumn)
        If column IsNot Nothing Then
            Columns.Remove(column)
        End If
    End Sub

    <RelayCommand>
    Private Sub AddCard()
        If SelectedColumn IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(NewCardTitle) Then
            Dim newCard = New BoardCard() With {
                .Title = NewCardTitle,
                .Description = NewCardDescription,
                .ColumnId = SelectedColumn.Id,
                .Priority = "Medium"
            }
            SelectedColumn.Cards.Add(newCard)
            NewCardTitle = ""
            NewCardDescription = ""
            IsAddingCard = False
        End If
    End Sub

    <RelayCommand>
    Private Sub RemoveCard(card As BoardCard)
        If card IsNot Nothing Then
            Dim column = Columns.FirstOrDefault(Function(c) c.Id = card.ColumnId)
            If column IsNot Nothing Then
                column.Cards.Remove(card)
            End If
        End If
    End Sub

    <RelayCommand>
    Private Sub EditCard(card As BoardCard)
        SelectedCard = card
    End Sub

    <RelayCommand>
    Private Sub SaveCard()
        If SelectedCard IsNot Nothing Then
            SelectedCard.UpdatedAt = DateTime.Now
            SelectedCard = Nothing
        End If
    End Sub

    <RelayCommand>
    Private Sub MoveCard(parameters As Object())
        If parameters?.Length >= 2 Then
            Dim card = TryCast(parameters(0), BoardCard)
            Dim targetColumn = TryCast(parameters(1), BoardColumn)
            
            If card IsNot Nothing AndAlso targetColumn IsNot Nothing Then
                ' Remove from current column
                Dim currentColumn = Columns.FirstOrDefault(Function(c) c.Id = card.ColumnId)
                If currentColumn IsNot Nothing Then
                    currentColumn.Cards.Remove(card)
                End If
                
                ' Add to target column
                card.ColumnId = targetColumn.Id
                targetColumn.Cards.Add(card)
                card.UpdatedAt = DateTime.Now
            End If
        End If
    End Sub

    <RelayCommand>
    Private Sub Search()
        FilteredCards.Clear()
        
        If String.IsNullOrWhiteSpace(SearchText) Then
            Return
        End If
        
        For Each column In Columns
            For Each card In column.Cards
                If card.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) OrElse
                   card.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase) Then
                    FilteredCards.Add(card)
                End If
            Next
        Next
    End Sub

    <RelayCommand>
    Private Sub FilterByPriority(priority As String)
        FilteredCards.Clear()
        
        For Each column In Columns
            For Each card In column.Cards.Where(Function(c) c.Priority = priority)
                FilteredCards.Add(card)
            Next
        Next
    End Sub

    <RelayCommand>
    Private Sub FilterByDueDate(days As Integer)
        FilteredCards.Clear()
        Dim targetDate = DateTime.Now.AddDays(days)
        
        For Each column In Columns
            For Each card In column.Cards.Where(Function(c) c.DueDate.HasValue AndAlso c.DueDate.Value <= targetDate)
                FilteredCards.Add(card)
            Next
        Next
    End Sub

    <RelayCommand>
    Private Sub ClearFilters()
        FilteredCards.Clear()
        SearchText = ""
    End Sub

    Public Async Function LoadBoardAsync(viewId As String) As Task
        CurrentView = Await _viewService.GetViewAsync(viewId)
        If CurrentView IsNot Nothing Then
            InitializeDefaultColumns()
            InitializeSampleCards()
        End If
    End Function

    Private Sub InitializeDefaultColumns()
        Columns.Clear()
        
        Columns.Add(New BoardColumn() With {
            .Name = "To Do",
            .Color = "#FFEBEE"
        })
        
        Columns.Add(New BoardColumn() With {
            .Name = "In Progress",
            .Color = "#FFF3E0"
        })
        
        Columns.Add(New BoardColumn() With {
            .Name = "Review",
            .Color = "#E8F5E8"
        })
        
        Columns.Add(New BoardColumn() With {
            .Name = "Done",
            .Color = "#E3F2FD"
        })
    End Sub

    Private Sub InitializeSampleCards()
        ' Add sample cards to demonstrate functionality
        Dim todoColumn = Columns(0)
        Dim inProgressColumn = Columns(1)
        Dim reviewColumn = Columns(2)
        Dim doneColumn = Columns(3)

        ' To Do cards
        todoColumn.Cards.Add(New BoardCard() With {
            .Title = "Design UI Mockups",
            .Description = "Create wireframes and mockups for the new feature",
            .Priority = "High",
            .DueDate = DateTime.Now.AddDays(3),
            .ColumnId = todoColumn.Id,
            .Tags = New List(Of String) From {"Design", "UI/UX"}
        })

        todoColumn.Cards.Add(New BoardCard() With {
            .Title = "Research Competitors",
            .Description = "Analyze competitor products and features",
            .Priority = "Medium",
            .DueDate = DateTime.Now.AddDays(5),
            .ColumnId = todoColumn.Id,
            .Tags = New List(Of String) From {"Research", "Analysis"}
        })

        ' In Progress cards
        inProgressColumn.Cards.Add(New BoardCard() With {
            .Title = "Implement Authentication",
            .Description = "Add user login and registration functionality",
            .Priority = "High",
            .DueDate = DateTime.Now.AddDays(2),
            .ColumnId = inProgressColumn.Id,
            .Tags = New List(Of String) From {"Backend", "Security"}
        })

        ' Review cards
        reviewColumn.Cards.Add(New BoardCard() With {
            .Title = "Code Review - API Endpoints",
            .Description = "Review and test new API endpoints",
            .Priority = "Medium",
            .DueDate = DateTime.Now.AddDays(1),
            .ColumnId = reviewColumn.Id,
            .Tags = New List(Of String) From {"Review", "API"}
        })

        ' Done cards
        doneColumn.Cards.Add(New BoardCard() With {
            .Title = "Setup Development Environment",
            .Description = "Configure development tools and dependencies",
            .Priority = "Low",
            .ColumnId = doneColumn.Id,
            .Tags = New List(Of String) From {"Setup", "DevOps"}
        })
    End Sub
End Class