Imports System.Globalization

Public Class BoolToFavoriteConverter
    Implements IValueConverter

    Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
        If TypeOf value Is Boolean Then
            Return If(DirectCast(value, Boolean), "⭐", "☆")
        End If
        Return "☆"
    End Function

    Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
        Throw New NotImplementedException()
    End Function
End Class

Public Class CountToBoolConverter
    Implements IValueConverter

    Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
        If TypeOf value Is Integer Then
            Return DirectCast(value, Integer) > 0
        End If
        Return False
    End Function

    Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
        Throw New NotImplementedException()
    End Function
End Class

Public Class InverseBoolConverter
    Implements IValueConverter

    Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
        If TypeOf value Is Boolean Then
            Return Not DirectCast(value, Boolean)
        End If
        Return True
    End Function

    Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
        If TypeOf value Is Boolean Then
            Return Not DirectCast(value, Boolean)
        End If
        Return False
    End Function
End Class

Public Class NullToBoolConverter
    Implements IValueConverter

    Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
        Return value IsNot Nothing
    End Function

    Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
        Throw New NotImplementedException()
    End Function
End Class

Public Class PriorityToColorConverter
    Implements IValueConverter

    Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
        If TypeOf value Is String Then
            Select Case DirectCast(value, String).ToLower()
                Case "high"
                    Return Color.FromArgb("#F44336")
                Case "medium"
                    Return Color.FromArgb("#FF9800")
                Case "low"
                    Return Color.FromArgb("#4CAF50")
                Case Else
                    Return Color.FromArgb("#9E9E9E")
            End Select
        End If
        Return Color.FromArgb("#9E9E9E")
    End Function

    Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
        Throw New NotImplementedException()
    End Function
End Class

Public Class MessageTypeToColorConverter
    Implements IValueConverter

    Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
        If TypeOf value Is MessageType Then
            Select Case DirectCast(value, MessageType)
                Case MessageType.User
                    Return Color.FromArgb("#E3F2FD")
                Case MessageType.Assistant
                    Return Color.FromArgb("#F5F5F5")
                Case MessageType.System
                    Return Color.FromArgb("#FFF3E0")
                Case Else
                    Return Color.FromArgb("#FFFFFF")
            End Select
        End If
        Return Color.FromArgb("#FFFFFF")
    End Function

    Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
        Throw New NotImplementedException()
    End Function
End Class

Public Class MessageTypeToIconConverter
    Implements IValueConverter

    Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
        If TypeOf value Is MessageType Then
            Select Case DirectCast(value, MessageType)
                Case MessageType.User
                    Return "👤"
                Case MessageType.Assistant
                    Return "🤖"
                Case MessageType.System
                    Return "⚙️"
                Case Else
                    Return "💬"
            End Select
        End If
        Return "💬"
    End Function

    Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
        Throw New NotImplementedException()
    End Function
End Class

Public Class MessageTypeToMarginConverter
    Implements IValueConverter

    Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
        If TypeOf value Is MessageType Then
            Select Case DirectCast(value, MessageType)
                Case MessageType.User
                    Return New Thickness(50, 5, 10, 5)
                Case MessageType.Assistant
                    Return New Thickness(10, 5, 50, 5)
                Case MessageType.System
                    Return New Thickness(10, 5, 10, 5)
                Case Else
                    Return New Thickness(10, 5, 10, 5)
            End Select
        End If
        Return New Thickness(10, 5, 10, 5)
    End Function

    Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
        Throw New NotImplementedException()
    End Function
End Class

Public Class StringEqualConverter
    Implements IValueConverter

    Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
        If value IsNot Nothing AndAlso parameter IsNot Nothing Then
            Return value.ToString().Equals(parameter.ToString(), StringComparison.OrdinalIgnoreCase)
        End If
        Return False
    End Function

    Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
        Throw New NotImplementedException()
    End Function
End Class

Public Class DateTimeToTimeConverter
    Implements IValueConverter

    Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
        If TypeOf value Is DateTime Then
            Return DirectCast(value, DateTime).TimeOfDay
        End If
        Return TimeSpan.Zero
    End Function

    Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
        If TypeOf value Is TimeSpan Then
            Return DateTime.Today.Add(DirectCast(value, TimeSpan))
        End If
        Return DateTime.Now
    End Function
End Class

Public Class NullToTextConverter
    Implements IValueConverter

    Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
        Dim options = parameter?.ToString()?.Split("|"c)
        If options IsNot Nothing AndAlso options.Length >= 2 Then
            Return If(value Is Nothing, options(0), options(1))
        End If
        Return If(value Is Nothing, "Add", "Edit")
    End Function

    Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
        Throw New NotImplementedException()
    End Function
End Class