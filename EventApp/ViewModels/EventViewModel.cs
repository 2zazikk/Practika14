using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using EventApp.Models;
using EventApp.Services;

namespace EventApp.ViewModels;

public class EventViewModel : INotifyPropertyChanged
{
    private readonly EventService _eventService;

    public ObservableCollection<EventModel> Events => _eventService.Events;

    private EventModel? _selectedEvent;
    public EventModel? SelectedEvent
    {
        get => _selectedEvent;
        set
        {
            _selectedEvent = value;
            OnPropertyChanged(nameof(SelectedEvent));
        }
    }

    private string? _notification;
    public string? Notification
    {
        get => _notification;
        set
        {
            _notification = value;
            OnPropertyChanged(nameof(Notification));
        }
    }

    private DateTime _selectedDate = DateTime.Today;
    public DateTime SelectedDate
    {
        get => _selectedDate;
        set
        {
            _selectedDate = value;
            OnPropertyChanged(nameof(SelectedDate));
        }
    }

    public ICommand RegisterCommand { get; }

    public EventViewModel()
    {
        _eventService = new EventService();
        RegisterCommand = new AsyncRelayCommand(RegisterAsync);
    }

    private async Task RegisterAsync()
    {
        if (SelectedEvent == null)
        {
            Notification = "❌ Выберите мероприятие из списка!";
            return;
        }

        Notification = "📧 Отправка приглашения... (3 секунды)";
        await Task.Delay(3000);

        var participant = new ParticipantModel
        {
            Name = "User",
            Email = "user@example.com"
        };

        await _eventService.RegisterParticipantAsync(SelectedEvent, participant);
        Notification = $"✅ Вы зарегистрированы на «{SelectedEvent.Title}»!";
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}