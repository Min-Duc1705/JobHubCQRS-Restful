using MediatR;

namespace JobHubCQRS.Common.Message;

// Handler cho Domain Event - 1 event có thể có nhiều Handler
// Ví dụ: JobPosted event → SendEmailHandler + UpdateStatisticsHandler
public interface IDomainEventHandler<TEvent> : INotificationHandler<TEvent>
    where TEvent : IDomainEvent
{ }
