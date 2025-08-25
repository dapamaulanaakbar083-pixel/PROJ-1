Namespace AppFlowyMAUI.Views
    <QueryProperty(NameOf(ViewId), "viewId")>
    Partial Public Class ChatPage
        Inherits ContentPage

        Private _viewModel As ChatViewModel

        Public Property ViewId As String

        Public Sub New(viewModel As ChatViewModel)
            InitializeComponent()
            _viewModel = viewModel
            BindingContext = _viewModel
        End Sub

        Protected Overrides Async Sub OnAppearing()
            MyBase.OnAppearing()
            If Not String.IsNullOrEmpty(ViewId) Then
                Await _viewModel.LoadChatAsync(ViewId)
            End If
        End Sub
    End Class
End Namespace