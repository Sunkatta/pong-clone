namespace Pong.Infrastructure.DomainEventHandlers
{
    using Pong.Domain.DomainEvents;
    using Pong.Infrastructure.Interfaces;
    using System;

    public class BallDirectionUpdatedDomainEventHandler : IDomainEventHandler<BallDirectionUpdatedDomainEvent>
    {
        public event Action<BallDirectionUpdatedDomainEvent> BallDirectionUpdated;

        public void Handle(BallDirectionUpdatedDomainEvent domainEvent)
        {
            this.BallDirectionUpdated(domainEvent);
        }
    }
}
