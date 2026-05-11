using System;
using System.Collections.ObjectModel;

namespace EventApp.Models;

public class EventModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public ObservableCollection<ParticipantModel> Participants { get; set; } = new();
}