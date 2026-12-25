using Godot;
using System;

public partial class Goals : StaticBody2D
{
   public void OnWallAreaEntered(RigidBody2D goal)
    {
        if (goal is Ball ball)
        {
            // Ball went off the side of the screen, reset it.
            ball.SpawnBall();
        }
    }
}

