using TS.App.Shared.Events;

namespace TS.Notification.EventPublishers.DTOs;

public record PublishData<TData, TEvent>(
    TData? Data,
    TEvent? Event)
    where TEvent : BaseEvent;
    
public record PublishData<TEvent>(
    TEvent? Event)
    where TEvent : BaseEvent;