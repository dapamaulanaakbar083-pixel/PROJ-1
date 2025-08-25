Namespace AppFlowyMAUI.Views
    <QueryProperty(NameOf(ViewId), "viewId")>
    Partial Public Class DocumentPage
        Inherits ContentPage

        Private _viewModel As DocumentViewModel

        Public Property ViewId As String

        Public Sub New(viewModel As DocumentViewModel)
            InitializeComponent()
            _viewModel = viewModel
            BindingContext = _viewModel
        End Sub

        Protected Overrides Async Sub OnAppearing()
            MyBase.OnAppearing()
            If Not String.IsNullOrEmpty(ViewId) Then
                Await _viewModel.LoadDocumentAsync(ViewId)
            End If
        End Sub
    End Class
End Namespace