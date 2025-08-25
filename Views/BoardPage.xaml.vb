Namespace AppFlowyMAUI.Views
    <QueryProperty(NameOf(ViewId), "viewId")>
    Partial Public Class BoardPage
        Inherits ContentPage

        Private _viewModel As BoardViewModel

        Public Property ViewId As String

        Public Sub New(viewModel As BoardViewModel)
            InitializeComponent()
            _viewModel = viewModel
            BindingContext = _viewModel
        End Sub

        Protected Overrides Async Sub OnAppearing()
            MyBase.OnAppearing()
            If Not String.IsNullOrEmpty(ViewId) Then
                Await _viewModel.LoadBoardAsync(ViewId)
            End If
        End Sub

        Private Sub OnCancelAddColumn(sender As Object, e As EventArgs)
            _viewModel.IsAddingColumn = False
            _viewModel.NewColumnName = ""
        End Sub

        Private Sub OnCancelAddCard(sender As Object, e As EventArgs)
            _viewModel.IsAddingCard = False
            _viewModel.NewCardTitle = ""
            _viewModel.NewCardDescription = ""
        End Sub

        Private Sub OnCancelEditCard(sender As Object, e As EventArgs)
            _viewModel.SelectedCard = Nothing
        End Sub
    End Class
End Namespace