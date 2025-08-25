Partial Public Class AppShell
    Inherits Shell

    Public Sub New()
        InitializeComponent()
        RegisterRoutes()
    End Sub

    Private Sub RegisterRoutes()
        ' Register routes for navigation
        Routing.RegisterRoute("home", GetType(Views.HomePage))
        Routing.RegisterRoute("documents", GetType(Views.DocumentListPage))
        Routing.RegisterRoute("document", GetType(Views.DocumentPage))
        Routing.RegisterRoute("grid", GetType(Views.GridPage))
        Routing.RegisterRoute("board", GetType(Views.BoardPage))
        Routing.RegisterRoute("calendar", GetType(Views.CalendarPage))
        Routing.RegisterRoute("chat", GetType(Views.ChatPage))
        Routing.RegisterRoute("settings/account", GetType(Views.AccountSettingsPage))
        Routing.RegisterRoute("settings/workspace", GetType(Views.WorkspaceSettingsPage))
        Routing.RegisterRoute("settings/appearance", GetType(Views.AppearanceSettingsPage))
        Routing.RegisterRoute("settings/cloud", GetType(Views.CloudSettingsPage))
        Routing.RegisterRoute("settings/notifications", GetType(Views.NotificationSettingsPage))
        Routing.RegisterRoute("settings/shortcuts", GetType(Views.ShortcutSettingsPage))
        Routing.RegisterRoute("trash", GetType(Views.TrashPage))
    End Sub
End Class