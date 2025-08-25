Namespace AppFlowyMAUI.Views
    <QueryProperty(NameOf(ViewId), "viewId")>
    Partial Public Class CalendarPage
        Inherits ContentPage

        Private _viewModel As CalendarViewModel

        Public Property ViewId As String

        Public Sub New(viewModel As CalendarViewModel)
            InitializeComponent()
            _viewModel = viewModel
            BindingContext = _viewModel
        End Sub

        Protected Overrides Async Sub OnAppearing()
            MyBase.OnAppearing()
            If Not String.IsNullOrEmpty(ViewId) Then
                Await _viewModel.LoadCalendarAsync(ViewId)
            End If
        End Sub

        Private Sub OnCancelEvent(sender As Object, e As EventArgs)
            _viewModel.IsAddingEvent = False
            _viewModel.SelectedEvent = Nothing
        End Sub
    End Class
End Namespace