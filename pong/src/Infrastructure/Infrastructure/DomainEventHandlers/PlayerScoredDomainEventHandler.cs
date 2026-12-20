namespace Pong.Infrastructure.DomainEventHandlers
{
    using Pong.Domain.DomainEvents;
    using Pong.Infrastructure.Interfaces;
    using System;

    public class PlayerScoredDomainEventHandler : IDomainEventHandler<PlayerScoredDomainEvent>
    {
        public event Action<PlayerScoredDomainEvent> PlayerScored;

        public void Handle(PlayerScoredDomainEvent domainEvent)
        {
            this.PlayerScored(domainEvent);
        }
    }
}
