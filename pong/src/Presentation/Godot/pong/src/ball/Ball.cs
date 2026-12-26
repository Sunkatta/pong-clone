using Godot;
using System;

public partial class Ball : RigidBody2D
{

    //note here, float ends in f when decimal, all good, but if you don't put the f at the end, it will be a double and will cause an error when you try to assign it to a float variable
    //note 2 use const for speed, so it doesn't change, and also so it can be used in other classes without needing to create an instance of the class
    private const float Speed = 450.0f;

    private float currentSpeed = Speed;

    private Vector2 _initialPos;

    private RandomNumberGenerator _random = new RandomNumberGenerator();
    public override void _Ready()
    {
        _random.Randomize();
        //not a separate variable, but a property of the class, so it can be accessed from other classes without needing to create an instance of the class


        _initialPos = Position;

        ContactMonitor = true;
        MaxContactsReported = 4;

        BodyEntered += OnBodyEntered;

        SpawnBall();
    }
    public void SpawnBall()
    {
        GlobalPosition = _initialPos;

        LinearVelocity = Vector2.Zero;
        AngularVelocity = 0.0f;

        currentSpeed = Speed;

        Sleeping = false;

        float randomX = _random.RandfRange(0.7f, 1.0f);
        float randomY = _random.RandfRange(-0.7f, 0.7f);

        Vector2 direction = new Vector2(randomX, randomY).Normalized();

        if (_random.Randf() < 0.5f)
        {
            direction.X *= -1;
        }

        LinearVelocity = direction * currentSpeed;
    }
    private void OnBodyEntered(Node body)
    {
        if (body.IsInGroup("goals"))
        {
            CallDeferred(nameof(SpawnBall));
        }
        else if (body.IsInGroup("paddles") && body is Node2D paddle)
        {
            BounceOffPaddle(paddle);
        }
        else
        {
            currentSpeed += 10.0f;
            LinearVelocity = LinearVelocity.Normalized() * currentSpeed;
        }
    }
    private void BounceOffPaddle(Node2D paddle)
    {
        // Calculate where the ball hit relative to the paddle's centre.
        float difference = GlobalPosition.Y - paddle.GlobalPosition.Y;

        // Assuming the paddle is 100 pixels tall.
        float normalizedDifference = difference / 50.0f;

        normalizedDifference = Mathf.Clamp(normalizedDifference, -1.0f, 1.0f);

        // Maximum bounce angle of 60 degrees.
        float angle = normalizedDifference * Mathf.DegToRad(60.0f);

        // Determine whether the ball should travel left or right.
        float directionX = LinearVelocity.X < 0 ? 1.0f : -1.0f;

        Vector2 direction = new Vector2(
            directionX * Mathf.Cos(angle),
            Mathf.Sin(angle)
        );

        LinearVelocity = direction * currentSpeed;
    }
}
