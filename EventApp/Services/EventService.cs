using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using EventApp.Models;

namespace EventApp.Services;

public class EventService
{
    public ObservableCollection<EventModel> Events { get; } = new();

    public EventService()
    {
        Events.Add(new EventModel
        {
            Title = "Tech Meetup",
            Description = "IT конференция",
            Date = DateTime.Now.AddDays(2)
        });
        Events.Add(new EventModel
        {
            Title = "Game Event",
            Description = "Турнир",
            Date = DateTime.Now.AddDays(5)
        });
        Events.Add(new EventModel
        {
            Title = "Workshop MVVM",
            Description = "Практическое занятие",
            Date = DateTime.Today
        });
    }

    public async Task RegisterParticipantAsync(EventModel ev, ParticipantModel participant)
    {
        await Task.Delay(3000);
        ev.Participants.Add(participant);
    }
}