' Placeholder Views for AppFlowy MAUI
Namespace AppFlowyMAUI.Views
    Partial Public Class WorkspaceSettingsPage
        Inherits ContentPage
        Public Sub New()
            InitializeComponent()
            Content = New StackLayout With {
                .Children = {
                    New Label With {
                        .Text = "Workspace Settings",
                        .FontSize = 24,
                        .HorizontalOptions = LayoutOptions.Center,
                        .VerticalOptions = LayoutOptions.Center
                    }
                }
            }
        End Sub
    End Class

    Partial Public Class AppearanceSettingsPage
        Inherits ContentPage
        Public Sub New()
            InitializeComponent()
            Content = New StackLayout With {
                .Children = {
                    New Label With {
                        .Text = "Appearance Settings",
                        .FontSize = 24,
                        .HorizontalOptions = LayoutOptions.Center,
                        .VerticalOptions = LayoutOptions.Center
                    }
                }
            }
        End Sub
    End Class

    Partial Public Class CloudSettingsPage
        Inherits ContentPage
        Public Sub New()
            InitializeComponent()
            Content = New StackLayout With {
                .Children = {
                    New Label With {
                        .Text = "Cloud Settings",
                        .FontSize = 24,
                        .HorizontalOptions = LayoutOptions.Center,
                        .VerticalOptions = LayoutOptions.Center
                    }
                }
            }
        End Sub
    End Class

    Partial Public Class NotificationSettingsPage
        Inherits ContentPage
        Public Sub New()
            InitializeComponent()
            Content = New StackLayout With {
                .Children = {
                    New Label With {
                        .Text = "Notification Settings",
                        .FontSize = 24,
                        .HorizontalOptions = LayoutOptions.Center,
                        .VerticalOptions = LayoutOptions.Center
                    }
                }
            }
        End Sub
    End Class

    Partial Public Class ShortcutSettingsPage
        Inherits ContentPage
        Public Sub New()
            InitializeComponent()
            Content = New StackLayout With {
                .Children = {
                    New Label With {
                        .Text = "Shortcut Settings",
                        .FontSize = 24,
                        .HorizontalOptions = LayoutOptions.Center,
                        .VerticalOptions = LayoutOptions.Center
                    }
                }
            }
        End Sub
    End Class

    Partial Public Class TrashPage
        Inherits ContentPage
        Public Sub New()
            InitializeComponent()
            Content = New StackLayout With {
                .Children = {
                    New Label With {
                        .Text = "Trash",
                        .FontSize = 24,
                        .HorizontalOptions = LayoutOptions.Center,
                        .VerticalOptions = LayoutOptions.Center
                    }
                }
            }
        End Sub
    End Class
End Namespace