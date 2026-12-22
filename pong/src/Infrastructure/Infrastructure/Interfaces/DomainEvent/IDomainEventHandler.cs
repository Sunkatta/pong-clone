namespace Pong.Infrastructure.Interfaces
{
    using Pong.Domain.Abstractions;

    public interface IDomainEventHandler<in T> where T : IDomainEvent
    {
        void Handle(T domainEvent);
    }
}
