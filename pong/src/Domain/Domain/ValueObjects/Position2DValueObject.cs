namespace Pong.Domain.ValueObjects
{
    public readonly struct Position2DValueObject
    {
        public Position2DValueObject(float x, float y)
        {
            this.X = x;
            this.Y = y;
        }

        public float X { get; }

        public float Y { get; }
    }
}
