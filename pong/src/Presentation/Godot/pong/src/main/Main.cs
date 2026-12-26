using Godot;
using Microsoft.Extensions.DependencyInjection;
using Pong.Godot.Extensions;

public partial class NewScript : Node
{
    private ServiceProvider serviceProvider = null!;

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

    public override void _Ready()
    {
    }

    private void NewRound()
    {     
    }

    private void OnBallScored(int player)
    {

    }
}
