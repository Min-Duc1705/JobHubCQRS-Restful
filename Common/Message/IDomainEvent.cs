using MediatR;

namespace JobHubCQRS.Common.Message;

// Domain Event là một sự kiện đã xảy ra trong Domain
// Kế thừa INotification để MediatR có thể publish đến nhiều Handler
public interface IDomainEvent : INotification
{
    Guid Id { get; init; }
}
