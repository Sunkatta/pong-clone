namespace Pong.Infrastructure.DomainEventHandlers
{
    using Pong.Domain.DomainEvents;
    using Pong.Infrastructure.Interfaces;
    using System;

    public class PlayerMovedDomainEventHandler : IDomainEventHandler<PlayerMovedDomainEvent>
    {
        public event Action<PlayerMovedDomainEvent> PlayerMoved;

        public void Handle(PlayerMovedDomainEvent domainEvent)
        {
            this.PlayerMoved(domainEvent);
        }
    }
}
