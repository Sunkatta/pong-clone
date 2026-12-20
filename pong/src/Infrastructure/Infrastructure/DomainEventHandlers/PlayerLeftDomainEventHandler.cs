namespace Pong.Infrastructure.DomainEventHandlers
{
    using Pong.Domain.DomainEvents;
    using Pong.Infrastructure.Interfaces;
    using System;

    public class PlayerLeftDomainEventHandler : IDomainEventHandler<PlayerLeftDomainEvent>
    {
        public event Action<PlayerLeftDomainEvent> PlayerLeft;

        public void Handle(PlayerLeftDomainEvent domainEvent)
        {
            this.PlayerLeft(domainEvent);
        }
    }
}
