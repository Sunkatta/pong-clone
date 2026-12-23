using Godot;
using Microsoft.Extensions.DependencyInjection;
using Pong.Godot.Extensions;

public partial class Main : Node2D
{
	private ServiceProvider serviceProvider = null!;

	public override void _Ready()
	{
		this.GetNode<BallController>("Ball").Initialize(serviceProvider);
	}

	public override void _EnterTree()
	{
		var services = new ServiceCollection();

		services.AddGameServices();

		this.serviceProvider = services.BuildServiceProvider(
			new ServiceProviderOptions
			{
				ValidateScopes = true,
				ValidateOnBuild = true
			});
	}

	public override void _ExitTree()
	{
		this.serviceProvider?.Dispose();
	}
}
