namespace Pong.Domain.DomainEvents
{
    using Pong.Domain.Abstractions;
    using Pong.Domain.ValueObjects;

    public class BallMovedDomainEvent : IDomainEvent
    {
        public BallMovedDomainEvent(Position2DValueObject newPosition)
        {
            this.NewPosition = newPosition;
        }

        public Position2DValueObject NewPosition { get; }
    }
}
