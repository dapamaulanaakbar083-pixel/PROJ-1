Public Class NavigationService
    Implements INavigationService

    Public Property CurrentRoute As String Implements INavigationService.CurrentRoute

    Public Async Function NavigateToAsync(route As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As Task Implements INavigationService.NavigateToAsync
        CurrentRoute = route
        
        If parameters IsNot Nothing Then
            Dim queryParams = String.Join("&", parameters.Select(Function(kvp) $"{kvp.Key}={Uri.EscapeDataString(kvp.Value?.ToString() ?? "")}"))
            If Not String.IsNullOrEmpty(queryParams) Then
                route = $"{route}?{queryParams}"
            End If
        End If

        Await Shell.Current.GoToAsync(route)
    End Function

    Public Async Function GoBackAsync() As Task Implements INavigationService.GoBackAsync
        Await Shell.Current.GoToAsync("..")
    End Function
End Class

Public Class ThemeService
    Implements IThemeService

    Private _currentTheme As String = "Light"

    Public Property CurrentTheme As String Implements IThemeService.CurrentTheme
        Get
            Return _currentTheme
        End Get
        Set(value As String)
            _currentTheme = value
        End Set
    End Property

    Public Async Function GetAvailableThemesAsync() As Task(Of List(Of String)) Implements IThemeService.GetAvailableThemesAsync
        Await Task.Delay(1)
        Return New List(Of String) From {"Light", "Dark", "Auto"}
    End Function

    Public Async Function SetThemeAsync(themeName As String) As Task(Of Boolean) Implements IThemeService.SetThemeAsync
        Await Task.Delay(1)
        CurrentTheme = themeName
        
        ' Apply theme logic here
        Select Case themeName.ToLower()
            Case "dark"
                Application.Current.UserAppTheme = AppTheme.Dark
            Case "light"
                Application.Current.UserAppTheme = AppTheme.Light
            Case "auto"
                Application.Current.UserAppTheme = AppTheme.Unspecified
        End Select
        
        Return True
    End Function
End Class