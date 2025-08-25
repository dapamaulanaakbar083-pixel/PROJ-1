Imports CommunityToolkit.Mvvm.ComponentModel
Imports CommunityToolkit.Mvvm.Input

Partial Public Class DocumentViewModel
    Inherits ObservableObject

    Private ReadOnly _viewService As IViewService

    <ObservableProperty>
    Private _currentView As ViewInfo

    <ObservableProperty>
    Private _documentContent As String

    <ObservableProperty>
    Private _isEditing As Boolean

    <ObservableProperty>
    Private _title As String

    <ObservableProperty>
    Private _wordCount As Integer

    <ObservableProperty>
    Private _characterCount As Integer

    <ObservableProperty>
    Private _isAutoSaving As Boolean

    <ObservableProperty>
    Private _lastSaved As DateTime?

    Public Sub New(viewService As IViewService)
        _viewService = viewService
        DocumentContent = ""
        IsEditing = False
        Title = "Untitled Document"
    End Sub

    <RelayCommand>
    Private Sub StartEditing()
        IsEditing = True
    End Sub

    <RelayCommand>
    Private Sub StopEditing()
        IsEditing = False
        Task.Run(Async Function() Await SaveDocumentAsync())
    End Sub

    <RelayCommand>
    Private Async Function SaveDocumentAsync() As Task
        If CurrentView IsNot Nothing Then
            IsAutoSaving = True
            Try
                ' Simulate saving document content
                Await Task.Delay(500)
                CurrentView.Name = If(String.IsNullOrWhiteSpace(Title), "Untitled Document", Title)
                CurrentView.UpdatedAt = DateTime.Now
                Await _viewService.UpdateViewAsync(CurrentView)
                LastSaved = DateTime.Now
            Finally
                IsAutoSaving = False
            End Try
        End If
    End Function

    <RelayCommand>
    Private Sub InsertHeading(level As Integer)
        Dim headingPrefix = New String("#"c, level) & " "
        InsertText(headingPrefix)
    End Sub

    <RelayCommand>
    Private Sub InsertBulletList()
        InsertText("• ")
    End Sub

    <RelayCommand>
    Private Sub InsertNumberedList()
        InsertText("1. ")
    End Sub

    <RelayCommand>
    Private Sub InsertTable()
        Dim tableText = "|  |  |  |" & Environment.NewLine & "|--|--|--|" & Environment.NewLine & "|  |  |  |"
        InsertText(tableText)
    End Sub

    <RelayCommand>
    Private Sub InsertLink()
        InsertText("[Link Text](https://example.com)")
    End Sub

    <RelayCommand>
    Private Sub InsertImage()
        InsertText("![Image Alt Text](image-url)")
    End Sub

    <RelayCommand>
    Private Sub InsertCodeBlock()
        InsertText("```" & Environment.NewLine & "Code here" & Environment.NewLine & "```")
    End Sub

    <RelayCommand>
    Private Sub InsertQuote()
        InsertText("> ")
    End Sub

    <RelayCommand>
    Private Sub ToggleBold()
        InsertText("**bold text**")
    End Sub

    <RelayCommand>
    Private Sub ToggleItalic()
        InsertText("*italic text*")
    End Sub

    <RelayCommand>
    Private Sub ToggleStrikethrough()
        InsertText("~~strikethrough text~~")
    End Sub

    Private Sub InsertText(text As String)
        DocumentContent = DocumentContent & text
        UpdateCounts()
    End Sub

    Partial Private Sub OnDocumentContentChanged(value As String)
        UpdateCounts()
        
        ' Auto-save after 2 seconds of inactivity
        Task.Run(Async Function()
                     Await Task.Delay(2000)
                     If Not IsAutoSaving Then
                         Await SaveDocumentAsync()
                     End If
                 End Function)
    End Sub

    Partial Private Sub OnTitleChanged(value As String)
        If CurrentView IsNot Nothing Then
            CurrentView.Name = If(String.IsNullOrWhiteSpace(value), "Untitled Document", value)
        End If
    End Sub

    Private Sub UpdateCounts()
        If String.IsNullOrEmpty(DocumentContent) Then
            WordCount = 0
            CharacterCount = 0
        Else
            CharacterCount = DocumentContent.Length
            WordCount = DocumentContent.Split(New Char() {" "c, Environment.NewLine(0), Environment.NewLine(1)}, StringSplitOptions.RemoveEmptyEntries).Length
        End If
    End Sub

    Public Async Function LoadDocumentAsync(viewId As String) As Task
        CurrentView = Await _viewService.GetViewAsync(viewId)
        If CurrentView IsNot Nothing Then
            Title = CurrentView.Name
            ' In a real app, you would load the document content from storage
            DocumentContent = $"# {CurrentView.Name}" & Environment.NewLine & Environment.NewLine & "Start writing your document here..."
            UpdateCounts()
        End If
    End Function
End Class