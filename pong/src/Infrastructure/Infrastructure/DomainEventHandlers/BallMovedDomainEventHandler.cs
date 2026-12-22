namespace Pong.Infrastructure.DomainEventHandlers
{
    using Pong.Domain.DomainEvents;
    using Pong.Infrastructure.Interfaces;
    using System;

    public class BallMovedDomainEventHandler : IDomainEventHandler<BallMovedDomainEvent>
    {
        public event Action<BallMovedDomainEvent> BallMoved;

        public void Handle(BallMovedDomainEvent domainEvent)
        {
            this.BallMoved?.Invoke(domainEvent);
        }
    }
}
