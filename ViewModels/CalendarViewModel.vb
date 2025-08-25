Imports CommunityToolkit.Mvvm.ComponentModel
Imports CommunityToolkit.Mvvm.Input
Imports System.Collections.ObjectModel

Public Class CalendarEvent
    Public Property Id As String
    Public Property Title As String
    Public Property Description As String
    Public Property StartDate As DateTime
    Public Property EndDate As DateTime
    Public Property IsAllDay As Boolean
    Public Property Color As String
    Public Property Category As String
    Public Property Reminder As TimeSpan?
    Public Property Recurrence As String
    Public Property CreatedAt As DateTime
    Public Property UpdatedAt As DateTime

    Public Sub New()
        Id = Guid.NewGuid().ToString()
        StartDate = DateTime.Now
        EndDate = DateTime.Now.AddHours(1)
        Color = "#2196F3"
        CreatedAt = DateTime.Now
        UpdatedAt = DateTime.Now
    End Sub
End Class

Partial Public Class CalendarViewModel
    Inherits ObservableObject

    Private ReadOnly _viewService As IViewService

    <ObservableProperty>
    Private _currentView As ViewInfo

    <ObservableProperty>
    Private _currentDate As DateTime

    <ObservableProperty>
    Private _selectedDate As DateTime

    <ObservableProperty>
    Private _events As ObservableCollection(Of CalendarEvent)

    <ObservableProperty>
    Private _dayEvents As ObservableCollection(Of CalendarEvent)

    <ObservableProperty>
    Private _weekEvents As ObservableCollection(Of CalendarEvent)

    <ObservableProperty>
    Private _monthEvents As ObservableCollection(Of CalendarEvent)

    <ObservableProperty>
    Private _selectedEvent As CalendarEvent

    <ObservableProperty>
    Private _isAddingEvent As Boolean

    <ObservableProperty>
    Private _newEventTitle As String

    <ObservableProperty>
    Private _newEventDescription As String

    <ObservableProperty>
    Private _newEventStartDate As DateTime

    <ObservableProperty>
    Private _newEventEndDate As DateTime

    <ObservableProperty>
    Private _newEventIsAllDay As Boolean

    <ObservableProperty>
    Private _newEventCategory As String

    <ObservableProperty>
    Private _viewMode As String

    <ObservableProperty>
    Private _weekDays As ObservableCollection(Of DateTime)

    <ObservableProperty>
    Private _monthDays As ObservableCollection(Of DateTime)

    Public ReadOnly Property Categories As List(Of String)
        Get
            Return New List(Of String) From {"Work", "Personal", "Meeting", "Deadline", "Holiday", "Other"}
        End Get
    End Property

    Public Sub New(viewService As IViewService)
        _viewService = viewService
        Events = New ObservableCollection(Of CalendarEvent)()
        DayEvents = New ObservableCollection(Of CalendarEvent)()
        WeekEvents = New ObservableCollection(Of CalendarEvent)()
        MonthEvents = New ObservableCollection(Of CalendarEvent)()
        WeekDays = New ObservableCollection(Of DateTime)()
        MonthDays = New ObservableCollection(Of DateTime)()
        
        CurrentDate = DateTime.Today
        SelectedDate = DateTime.Today
        NewEventStartDate = DateTime.Now
        NewEventEndDate = DateTime.Now.AddHours(1)
        ViewMode = "Month"
        
        UpdateCalendarView()
    End Sub

    <RelayCommand>
    Private Sub AddEvent()
        If Not String.IsNullOrWhiteSpace(NewEventTitle) Then
            Dim newEvent = New CalendarEvent() With {
                .Title = NewEventTitle,
                .Description = NewEventDescription,
                .StartDate = NewEventStartDate,
                .EndDate = NewEventEndDate,
                .IsAllDay = NewEventIsAllDay,
                .Category = If(String.IsNullOrEmpty(NewEventCategory), "Other", NewEventCategory),
                .Color = GetCategoryColor(NewEventCategory)
            }
            
            Events.Add(newEvent)
            ClearNewEventForm()
            IsAddingEvent = False
            UpdateCalendarView()
        End If
    End Sub

    <RelayCommand>
    Private Sub EditEvent(calendarEvent As CalendarEvent)
        SelectedEvent = calendarEvent
        If SelectedEvent IsNot Nothing Then
            NewEventTitle = SelectedEvent.Title
            NewEventDescription = SelectedEvent.Description
            NewEventStartDate = SelectedEvent.StartDate
            NewEventEndDate = SelectedEvent.EndDate
            NewEventIsAllDay = SelectedEvent.IsAllDay
            NewEventCategory = SelectedEvent.Category
            IsAddingEvent = True
        End If
    End Sub

    <RelayCommand>
    Private Sub SaveEvent()
        If SelectedEvent IsNot Nothing Then
            SelectedEvent.Title = NewEventTitle
            SelectedEvent.Description = NewEventDescription
            SelectedEvent.StartDate = NewEventStartDate
            SelectedEvent.EndDate = NewEventEndDate
            SelectedEvent.IsAllDay = NewEventIsAllDay
            SelectedEvent.Category = If(String.IsNullOrEmpty(NewEventCategory), "Other", NewEventCategory)
            SelectedEvent.Color = GetCategoryColor(NewEventCategory)
            SelectedEvent.UpdatedAt = DateTime.Now
            
            ClearNewEventForm()
            SelectedEvent = Nothing
            IsAddingEvent = False
            UpdateCalendarView()
        End If
    End Sub

    <RelayCommand>
    Private Sub DeleteEvent(calendarEvent As CalendarEvent)
        If calendarEvent IsNot Nothing Then
            Events.Remove(calendarEvent)
            UpdateCalendarView()
        End If
    End Sub

    <RelayCommand>
    Private Sub PreviousPeriod()
        Select Case ViewMode
            Case "Day"
                CurrentDate = CurrentDate.AddDays(-1)
            Case "Week"
                CurrentDate = CurrentDate.AddDays(-7)
            Case "Month"
                CurrentDate = CurrentDate.AddMonths(-1)
        End Select
        UpdateCalendarView()
    End Sub

    <RelayCommand>
    Private Sub NextPeriod()
        Select Case ViewMode
            Case "Day"
                CurrentDate = CurrentDate.AddDays(1)
            Case "Week"
                CurrentDate = CurrentDate.AddDays(7)
            Case "Month"
                CurrentDate = CurrentDate.AddMonths(1)
        End Select
        UpdateCalendarView()
    End Sub

    <RelayCommand>
    Private Sub Today()
        CurrentDate = DateTime.Today
        SelectedDate = DateTime.Today
        UpdateCalendarView()
    End Sub

    <RelayCommand>
    Private Sub ChangeViewMode(mode As String)
        ViewMode = mode
        UpdateCalendarView()
    End Sub

    <RelayCommand>
    Private Sub SelectDate(selectedDate As DateTime)
        Me.SelectedDate = selectedDate
        UpdateDayEvents()
    End Sub

    Private Sub UpdateCalendarView()
        Select Case ViewMode
            Case "Day"
                UpdateDayEvents()
            Case "Week"
                UpdateWeekView()
            Case "Month"
                UpdateMonthView()
        End Select
    End Sub

    Private Sub UpdateDayEvents()
        DayEvents.Clear()
        For Each calendarEvent In Events.Where(Function(e) e.StartDate.Date = SelectedDate.Date)
            DayEvents.Add(calendarEvent)
        Next
    End Sub

    Private Sub UpdateWeekView()
        WeekDays.Clear()
        WeekEvents.Clear()
        
        Dim startOfWeek = CurrentDate.AddDays(-(CInt(CurrentDate.DayOfWeek)))
        For i = 0 To 6
            WeekDays.Add(startOfWeek.AddDays(i))
        Next
        
        For Each calendarEvent In Events.Where(Function(e) e.StartDate.Date >= startOfWeek.Date AndAlso e.StartDate.Date < startOfWeek.AddDays(7).Date)
            WeekEvents.Add(calendarEvent)
        Next
    End Sub

    Private Sub UpdateMonthView()
        MonthDays.Clear()
        MonthEvents.Clear()
        
        Dim firstDayOfMonth = New DateTime(CurrentDate.Year, CurrentDate.Month, 1)
        Dim startOfCalendar = firstDayOfMonth.AddDays(-(CInt(firstDayOfMonth.DayOfWeek)))
        
        For i = 0 To 41 ' 6 weeks * 7 days
            MonthDays.Add(startOfCalendar.AddDays(i))
        Next
        
        For Each calendarEvent In Events.Where(Function(e) e.StartDate.Year = CurrentDate.Year AndAlso e.StartDate.Month = CurrentDate.Month)
            MonthEvents.Add(calendarEvent)
        Next
    End Sub

    Private Sub ClearNewEventForm()
        NewEventTitle = ""
        NewEventDescription = ""
        NewEventStartDate = DateTime.Now
        NewEventEndDate = DateTime.Now.AddHours(1)
        NewEventIsAllDay = False
        NewEventCategory = ""
    End Sub

    Private Function GetCategoryColor(category As String) As String
        Select Case category?.ToLower()
            Case "work"
                Return "#FF5722"
            Case "personal"
                Return "#4CAF50"
            Case "meeting"
                Return "#2196F3"
            Case "deadline"
                Return "#F44336"
            Case "holiday"
                Return "#FF9800"
            Case Else
                Return "#9E9E9E"
        End Select
    End Function

    Public Async Function LoadCalendarAsync(viewId As String) As Task
        CurrentView = Await _viewService.GetViewAsync(viewId)
        If CurrentView IsNot Nothing Then
            InitializeSampleEvents()
            UpdateCalendarView()
        End If
    End Function

    Private Sub InitializeSampleEvents()
        Events.Clear()
        
        ' Add sample events for demonstration
        Events.Add(New CalendarEvent() With {
            .Title = "Team Meeting",
            .Description = "Weekly team sync meeting",
            .StartDate = DateTime.Today.AddHours(9),
            .EndDate = DateTime.Today.AddHours(10),
            .Category = "Meeting",
            .Color = GetCategoryColor("Meeting")
        })
        
        Events.Add(New CalendarEvent() With {
            .Title = "Project Deadline",
            .Description = "Submit project deliverables",
            .StartDate = DateTime.Today.AddDays(3),
            .EndDate = DateTime.Today.AddDays(3),
            .IsAllDay = True,
            .Category = "Deadline",
            .Color = GetCategoryColor("Deadline")
        })
        
        Events.Add(New CalendarEvent() With {
            .Title = "Doctor Appointment",
            .Description = "Annual check-up",
            .StartDate = DateTime.Today.AddDays(5).AddHours(14),
            .EndDate = DateTime.Today.AddDays(5).AddHours(15),
            .Category = "Personal",
            .Color = GetCategoryColor("Personal")
        })
        
        Events.Add(New CalendarEvent() With {
            .Title = "Conference Call",
            .Description = "Client presentation",
            .StartDate = DateTime.Today.AddDays(-2).AddHours(11),
            .EndDate = DateTime.Today.AddDays(-2).AddHours(12),
            .Category = "Work",
            .Color = GetCategoryColor("Work")
        })
    End Sub
End Class