Imports Microsoft.Extensions.Logging
Imports CommunityToolkit.Maui

Public Module MauiProgram
    Public Function CreateMauiApp() As MauiApp
        Dim builder = MauiApp.CreateBuilder()
        builder.UseMauiApp(Of App)() _
            .UseMauiCommunityToolkit() _
            .ConfigureFonts(Sub(fonts)
                                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular")
                                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold")
                            End Sub)

#If DEBUG Then
        builder.Services.AddLogging(Sub(logging) logging.AddDebug())
#End If

        ' Register ViewModels and Services
        RegisterServices(builder.Services)

        Return builder.Build()
    End Function

    Private Sub RegisterServices(services As IServiceCollection)
        ' ViewModels
        services.AddSingleton(Of MainShellViewModel)()
        services.AddTransient(Of DocumentViewModel)()
        services.AddTransient(Of DatabaseViewModel)()
        services.AddTransient(Of BoardViewModel)()
        services.AddTransient(Of CalendarViewModel)()
        services.AddTransient(Of ChatViewModel)()
        services.AddTransient(Of SettingsViewModel)()

        ' Services
        services.AddSingleton(Of IWorkspaceService, WorkspaceService)()
        services.AddSingleton(Of IViewService, ViewService)()
        services.AddSingleton(Of INavigationService, NavigationService)()
        services.AddSingleton(Of IThemeService, ThemeService)()
    End Sub
End Module