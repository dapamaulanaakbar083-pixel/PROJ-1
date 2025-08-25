Imports CommunityToolkit.Mvvm.ComponentModel
Imports CommunityToolkit.Mvvm.Input
Imports System.Collections.ObjectModel

Partial Public Class DatabaseViewModel
    Inherits ObservableObject

    Private ReadOnly _viewService As IViewService

    <ObservableProperty>
    Private _currentView As ViewInfo

    <ObservableProperty>
    Private _databaseData As DatabaseData

    <ObservableProperty>
    Private _filteredRows As ObservableCollection(Of DatabaseRow)

    <ObservableProperty>
    Private _selectedRow As DatabaseRow

    <ObservableProperty>
    Private _isAddingField As Boolean

    <ObservableProperty>
    Private _isAddingRow As Boolean

    <ObservableProperty>
    Private _newFieldName As String

    <ObservableProperty>
    Private _newFieldType As FieldType

    <ObservableProperty>
    Private _filters As ObservableCollection(Of DatabaseFilter)

    <ObservableProperty>
    Private _sorts As ObservableCollection(Of DatabaseSort)

    <ObservableProperty>
    Private _searchText As String

    Public Sub New(viewService As IViewService)
        _viewService = viewService
        DatabaseData = New DatabaseData()
        FilteredRows = New ObservableCollection(Of DatabaseRow)()
        Filters = New ObservableCollection(Of DatabaseFilter)()
        Sorts = New ObservableCollection(Of DatabaseSort)()
    End Sub

    <RelayCommand>
    Private Sub AddField()
        If Not String.IsNullOrWhiteSpace(NewFieldName) Then
            Dim newField = New DatabaseField() With {
                .Name = NewFieldName,
                .FieldType = NewFieldType
            }
            DatabaseData.Fields.Add(newField)
            NewFieldName = ""
            IsAddingField = False
            OnPropertyChanged(NameOf(DatabaseData))
        End If
    End Sub

    <RelayCommand>
    Private Sub RemoveField(field As DatabaseField)
        If field IsNot Nothing AndAlso Not field.IsPrimary Then
            DatabaseData.Fields.Remove(field)
            ' Remove field data from all rows
            For Each row In DatabaseData.Rows
                row.Values.Remove(field.Id)
            Next
            OnPropertyChanged(NameOf(DatabaseData))
            ApplyFiltersAndSorts()
        End If
    End Sub

    <RelayCommand>
    Private Sub AddRow()
        Dim newRow = New DatabaseRow()
        For Each field In DatabaseData.Fields
            newRow.Values(field.Id) = GetDefaultValue(field.FieldType)
        Next
        DatabaseData.Rows.Add(newRow)
        FilteredRows.Add(newRow)
        IsAddingRow = False
    End Sub

    <RelayCommand>
    Private Sub RemoveRow(row As DatabaseRow)
        If row IsNot Nothing Then
            DatabaseData.Rows.Remove(row)
            FilteredRows.Remove(row)
        End If
    End Sub

    <RelayCommand>
    Private Sub EditRow(row As DatabaseRow)
        SelectedRow = row
    End Sub

    <RelayCommand>
    Private Sub SaveRow()
        If SelectedRow IsNot Nothing Then
            SelectedRow.UpdatedAt = DateTime.Now
            SelectedRow = Nothing
        End If
    End Sub

    <RelayCommand>
    Private Sub AddFilter()
        Filters.Add(New DatabaseFilter())
    End Sub

    <RelayCommand>
    Private Sub RemoveFilter(filter As DatabaseFilter)
        Filters.Remove(filter)
        ApplyFiltersAndSorts()
    End Sub

    <RelayCommand>
    Private Sub AddSort()
        Sorts.Add(New DatabaseSort())
    End Sub

    <RelayCommand>
    Private Sub RemoveSort(sort As DatabaseSort)
        Sorts.Remove(sort)
        ApplyFiltersAndSorts()
    End Sub

    <RelayCommand>
    Private Sub ApplyFiltersAndSorts()
        Dim rows = DatabaseData.Rows.AsEnumerable()

        ' Apply filters
        For Each filter In Filters
            If Not String.IsNullOrEmpty(filter.FieldId) AndAlso filter.Value IsNot Nothing Then
                rows = rows.Where(Function(row) ApplyFilter(row, filter))
            End If
        Next

        ' Apply sorts
        For Each sort In Sorts
            If Not String.IsNullOrEmpty(sort.FieldId) Then
                If sort.IsAscending Then
                    rows = rows.OrderBy(Function(row) GetFieldValue(row, sort.FieldId))
                Else
                    rows = rows.OrderByDescending(Function(row) GetFieldValue(row, sort.FieldId))
                End If
            End If
        Next

        ' Apply search
        If Not String.IsNullOrWhiteSpace(SearchText) Then
            rows = rows.Where(Function(row) ContainsSearchText(row, SearchText))
        End If

        FilteredRows.Clear()
        For Each row In rows
            FilteredRows.Add(row)
        Next
    End Sub

    <RelayCommand>
    Private Sub Search()
        ApplyFiltersAndSorts()
    End Sub

    <RelayCommand>
    Private Sub ExportToCsv()
        ' Implement CSV export functionality
    End Sub

    <RelayCommand>
    Private Sub ImportFromCsv()
        ' Implement CSV import functionality
    End Sub

    Private Function ApplyFilter(row As DatabaseRow, filter As DatabaseFilter) As Boolean
        Dim fieldValue = GetFieldValue(row, filter.FieldId)
        
        Select Case filter.Condition?.ToLower()
            Case "equals"
                Return fieldValue?.ToString() = filter.Value?.ToString()
            Case "contains"
                Return fieldValue?.ToString()?.Contains(filter.Value?.ToString(), StringComparison.OrdinalIgnoreCase) = True
            Case "greater"
                Return CompareValues(fieldValue, filter.Value) > 0
            Case "less"
                Return CompareValues(fieldValue, filter.Value) < 0
            Case Else
                Return True
        End Select
    End Function

    Private Function ContainsSearchText(row As DatabaseRow, searchText As String) As Boolean
        Return row.Values.Values.Any(Function(value) value?.ToString()?.Contains(searchText, StringComparison.OrdinalIgnoreCase) = True)
    End Function

    Private Function GetFieldValue(row As DatabaseRow, fieldId As String) As Object
        Return If(row.Values.ContainsKey(fieldId), row.Values(fieldId), Nothing)
    End Function

    Private Function CompareValues(value1 As Object, value2 As Object) As Integer
        If value1 Is Nothing AndAlso value2 Is Nothing Then Return 0
        If value1 Is Nothing Then Return -1
        If value2 Is Nothing Then Return 1
        
        If TypeOf value1 Is IComparable AndAlso TypeOf value2 Is IComparable Then
            Return DirectCast(value1, IComparable).CompareTo(value2)
        End If
        
        Return String.Compare(value1.ToString(), value2.ToString(), StringComparison.OrdinalIgnoreCase)
    End Function

    Private Function GetDefaultValue(fieldType As FieldType) As Object
        Select Case fieldType
            Case FieldType.Text, FieldType.URL, FieldType.Email, FieldType.Phone
                Return ""
            Case FieldType.Number
                Return 0
            Case FieldType.Date
                Return DateTime.Now
            Case FieldType.Checkbox
                Return False
            Case FieldType.Select, FieldType.MultiSelect
                Return New List(Of String)()
            Case Else
                Return ""
        End Select
    End Function

    Public Async Function LoadDatabaseAsync(viewId As String) As Task
        CurrentView = Await _viewService.GetViewAsync(viewId)
        If CurrentView IsNot Nothing Then
            DatabaseData = New DatabaseData() With {
                .ViewId = viewId,
                .Name = CurrentView.Name
            }

            ' Initialize with default fields
            InitializeDefaultFields()
            InitializeSampleData()
            ApplyFiltersAndSorts()
        End If
    End Function

    Private Sub InitializeDefaultFields()
        DatabaseData.Fields.Add(New DatabaseField() With {
            .Name = "Name",
            .FieldType = FieldType.Text,
            .IsPrimary = True,
            .IsRequired = True
        })
        DatabaseData.Fields.Add(New DatabaseField() With {
            .Name = "Status",
            .FieldType = FieldType.Select,
            .Options = New List(Of String) From {"Not Started", "In Progress", "Complete"}
        })
        DatabaseData.Fields.Add(New DatabaseField() With {
            .Name = "Priority",
            .FieldType = FieldType.Select,
            .Options = New List(Of String) From {"Low", "Medium", "High"}
        })
        DatabaseData.Fields.Add(New DatabaseField() With {
            .Name = "Due Date",
            .FieldType = FieldType.Date
        })
    End Sub

    Private Sub InitializeSampleData()
        For i = 1 To 5
            Dim row = New DatabaseRow()
            row.Values(DatabaseData.Fields(0).Id) = $"Task {i}"
            row.Values(DatabaseData.Fields(1).Id) = If(i Mod 3 = 0, "Complete", If(i Mod 2 = 0, "In Progress", "Not Started"))
            row.Values(DatabaseData.Fields(2).Id) = If(i Mod 3 = 0, "High", If(i Mod 2 = 0, "Medium", "Low"))
            row.Values(DatabaseData.Fields(3).Id) = DateTime.Now.AddDays(i)
            DatabaseData.Rows.Add(row)
        Next
    End Sub
End Class