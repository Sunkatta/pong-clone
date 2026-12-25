using Godot;

public partial class PlayerPaddle : CharacterBody2D
{
	[Export]
	public int Speed { get; set; } = 600;

	public static float GetYDir()
    {
        return Input.GetActionStrength("paddle_move_down") - Input.GetActionStrength("paddle_move_up");
    }
    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Vector2.Zero;
        direction.Y = GetYDir(); 

        Velocity = direction * Speed;

        MoveAndSlide();
	}
}
