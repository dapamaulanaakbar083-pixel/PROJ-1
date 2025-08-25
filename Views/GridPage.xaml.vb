Namespace AppFlowyMAUI.Views
    <QueryProperty(NameOf(ViewId), "viewId")>
    Partial Public Class GridPage
        Inherits ContentPage

        Private _viewModel As DatabaseViewModel

        Public Property ViewId As String

        Public Sub New(viewModel As DatabaseViewModel)
            InitializeComponent()
            _viewModel = viewModel
            BindingContext = _viewModel
        End Sub

        Protected Overrides Async Sub OnAppearing()
            MyBase.OnAppearing()
            If Not String.IsNullOrEmpty(ViewId) Then
                Await _viewModel.LoadDatabaseAsync(ViewId)
            End If
        End Sub

        Private Sub OnCancelAddField(sender As Object, e As EventArgs)
            _viewModel.IsAddingField = False
            _viewModel.NewFieldName = ""
        End Sub
    End Class
End Namespace