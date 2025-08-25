Imports CommunityToolkit.Mvvm.ComponentModel
Imports CommunityToolkit.Mvvm.Input
Imports System.Collections.ObjectModel

Public Enum MessageType
    User
    Assistant
    System
End Enum

Public Class ChatMessage
    Public Property Id As String
    Public Property Content As String
    Public Property MessageType As MessageType
    Public Property Timestamp As DateTime
    Public Property IsTyping As Boolean
    Public Property HasError As Boolean
    Public Property Tokens As Integer?

    Public Sub New()
        Id = Guid.NewGuid().ToString()
        Timestamp = DateTime.Now
    End Sub
End Class

Public Class ChatSession
    Public Property Id As String
    Public Property Title As String
    Public Property Messages As List(Of ChatMessage)
    Public Property CreatedAt As DateTime
    Public Property UpdatedAt As DateTime

    Public Sub New()
        Id = Guid.NewGuid().ToString()
        Messages = New List(Of ChatMessage)()
        CreatedAt = DateTime.Now
        UpdatedAt = DateTime.Now
    End Sub
End Class

Partial Public Class ChatViewModel
    Inherits ObservableObject

    Private ReadOnly _viewService As IViewService

    <ObservableProperty>
    Private _currentView As ViewInfo

    <ObservableProperty>
    Private _currentSession As ChatSession

    <ObservableProperty>
    Private _sessions As ObservableCollection(Of ChatSession)

    <ObservableProperty>
    Private _messages As ObservableCollection(Of ChatMessage)

    <ObservableProperty>
    Private _currentMessage As String

    <ObservableProperty>
    Private _isTyping As Boolean

    <ObservableProperty>
    Private _isLoading As Boolean

    <ObservableProperty>
    Private _selectedModel As String

    <ObservableProperty>
    Private _temperature As Double

    <ObservableProperty>
    Private _maxTokens As Integer

    <ObservableProperty>
    Private _systemPrompt As String

    Public ReadOnly Property AvailableModels As List(Of String)
        Get
            Return New List(Of String) From {"GPT-4", "GPT-3.5 Turbo", "Claude-3", "Gemini Pro", "Local Model"}
        End Get
    End Property

    Public ReadOnly Property PresetPrompts As List(Of String)
        Get
            Return New List(Of String) From {
                "Help me write a professional email",
                "Explain this concept simply",
                "Create a summary",
                "Generate creative ideas",
                "Code review and suggestions",
                "Translate this text",
                "Proofread and improve"
            }
        End Get
    End Property

    Public Sub New(viewService As IViewService)
        _viewService = viewService
        Sessions = New ObservableCollection(Of ChatSession)()
        Messages = New ObservableCollection(Of ChatMessage)()
        
        SelectedModel = "GPT-4"
        Temperature = 0.7
        MaxTokens = 2048
        SystemPrompt = "You are a helpful AI assistant. Provide clear, accurate, and helpful responses."
        
        CreateNewSession()
    End Sub

    <RelayCommand>
    Private Async Function SendMessageAsync() As Task
        If String.IsNullOrWhiteSpace(CurrentMessage) Then
            Return
        End If

        Dim userMessage = New ChatMessage() With {
            .Content = CurrentMessage,
            .MessageType = MessageType.User
        }

        Messages.Add(userMessage)
        CurrentSession.Messages.Add(userMessage)
        
        Dim messageToSend = CurrentMessage
        CurrentMessage = ""
        
        Await GenerateResponseAsync(messageToSend)
    End Function

    <RelayCommand>
    Private Async Function GenerateResponseAsync(userInput As String) As Task
        IsLoading = True
        IsTyping = True
        
        Try
            ' Add typing indicator
            Dim typingMessage = New ChatMessage() With {
                .Content = "AI is typing...",
                .MessageType = MessageType.Assistant,
                .IsTyping = True
            }
            Messages.Add(typingMessage)
            
            ' Simulate API call delay
            Await Task.Delay(2000)
            
            ' Remove typing indicator
            Messages.Remove(typingMessage)
            
            ' Generate response (simulated)
            Dim response = GenerateSimulatedResponse(userInput)
            
            Dim assistantMessage = New ChatMessage() With {
                .Content = response,
                .MessageType = MessageType.Assistant,
                .Tokens = response.Split(" "c).Length
            }
            
            Messages.Add(assistantMessage)
            CurrentSession.Messages.Add(assistantMessage)
            CurrentSession.UpdatedAt = DateTime.Now
            
        Catch ex As Exception
            Dim errorMessage = New ChatMessage() With {
                .Content = "Sorry, I encountered an error. Please try again.",
                .MessageType = MessageType.Assistant,
                .HasError = True
            }
            Messages.Add(errorMessage)
        Finally
            IsLoading = False
            IsTyping = False
        End Try
    End Function

    <RelayCommand>
    Private Sub UsePresetPrompt(prompt As String)
        CurrentMessage = prompt
    End Sub

    <RelayCommand>
    Private Sub CreateNewSession()
        Dim newSession = New ChatSession() With {
            .Title = $"Chat {Sessions.Count + 1}"
        }
        
        Sessions.Add(newSession)
        CurrentSession = newSession
        Messages.Clear()
        
        ' Add welcome message
        Dim welcomeMessage = New ChatMessage() With {
            .Content = "Hello! I'm your AI assistant. How can I help you today?",
            .MessageType = MessageType.Assistant
        }
        Messages.Add(welcomeMessage)
        CurrentSession.Messages.Add(welcomeMessage)
    End Sub

    <RelayCommand>
    Private Sub LoadSession(session As ChatSession)
        CurrentSession = session
        Messages.Clear()
        For Each message In session.Messages
            Messages.Add(message)
        Next
    End Sub

    <RelayCommand>
    Private Sub DeleteSession(session As ChatSession)
        Sessions.Remove(session)
        If CurrentSession Is session Then
            If Sessions.Count > 0 Then
                LoadSession(Sessions.First())
            Else
                CreateNewSession()
            End If
        End If
    End Sub

    <RelayCommand>
    Private Sub RenameSession(session As ChatSession)
        ' In a real app, this would open a dialog
        session.Title = $"Renamed Chat {DateTime.Now:HH:mm}"
    End Sub

    <RelayCommand>
    Private Sub ClearCurrentSession()
        CurrentSession.Messages.Clear()
        Messages.Clear()
        
        ' Add welcome message
        Dim welcomeMessage = New ChatMessage() With {
            .Content = "Session cleared. How can I help you?",
            .MessageType = MessageType.Assistant
        }
        Messages.Add(welcomeMessage)
        CurrentSession.Messages.Add(welcomeMessage)
    End Sub

    <RelayCommand>
    Private Sub CopyMessage(message As ChatMessage)
        ' In a real app, this would copy to clipboard
        ' Microsoft.Maui.Essentials.Clipboard.SetTextAsync(message.Content)
    End Sub

    <RelayCommand>
    Private Sub EditMessage(message As ChatMessage)
        If message.MessageType = MessageType.User Then
            CurrentMessage = message.Content
        End If
    End Sub

    <RelayCommand>
    Private Sub RegenerateResponse(message As ChatMessage)
        If message.MessageType = MessageType.Assistant Then
            ' Find the previous user message
            Dim messageIndex = Messages.IndexOf(message)
            If messageIndex > 0 Then
                Dim previousMessage = Messages(messageIndex - 1)
                If previousMessage.MessageType = MessageType.User Then
                    ' Remove the current assistant message
                    Messages.Remove(message)
                    CurrentSession.Messages.Remove(message)
                    
                    ' Generate new response
                    Task.Run(Async Function() Await GenerateResponseAsync(previousMessage.Content))
                End If
            End If
        End If
    End Sub

    <RelayCommand>
    Private Sub ExportChat()
        ' In a real app, this would export the chat to a file
        Dim exportContent = String.Join(Environment.NewLine & Environment.NewLine,
            CurrentSession.Messages.Select(Function(m) $"{m.MessageType}: {m.Content}"))
    End Sub

    Private Function GenerateSimulatedResponse(userInput As String) As String
        ' Simulate different types of responses based on input
        If userInput.ToLower().Contains("hello") OrElse userInput.ToLower().Contains("hi") Then
            Return "Hello! It's great to meet you. I'm here to help with any questions or tasks you might have. What would you like to work on today?"
        ElseIf userInput.ToLower().Contains("code") Then
            Return "I'd be happy to help with coding! I can assist with writing, reviewing, debugging, or explaining code in various programming languages. What specific coding task are you working on?"
        ElseIf userInput.ToLower().Contains("write") Then
            Return "I can definitely help with writing! Whether you need assistance with emails, documents, creative writing, or any other text, I'm here to help. What kind of writing project are you working on?"
        ElseIf userInput.ToLower().Contains("explain") Then
            Return "I love explaining things! I can break down complex topics into simpler terms, provide examples, and make sure you understand. What would you like me to explain?"
        Else
            Return $"Thank you for your message: ""{userInput}"". I understand you're looking for assistance, and I'm here to help! Could you provide a bit more detail about what you'd like to work on? I can help with writing, coding, analysis, creative tasks, and much more."
        End If
    End Function

    Public Async Function LoadChatAsync(viewId As String) As Task
        CurrentView = Await _viewService.GetViewAsync(viewId)
        If CurrentView IsNot Nothing AndAlso Sessions.Count = 0 Then
            CreateNewSession()
        End If
    End Function
End Class