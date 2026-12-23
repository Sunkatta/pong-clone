using Godot;
using Microsoft.Extensions.DependencyInjection;
using Pong.Application.Interfaces.UseCases;
using Pong.Application.UseCases;
using Pong.Domain.Enums;
using System;

public partial class BallController : Node
{
	private ICreateGameUseCase createGameUseCase;

	private IMoveBallUseCase moveBallUseCase;

	public void Initialize(IServiceProvider services)
	{
		this.createGameUseCase = services.GetService<ICreateGameUseCase>();
		this.moveBallUseCase = services.GetRequiredService<IMoveBallUseCase>();

		var game = this.createGameUseCase.Execute(new CreateGameCommand(GameType.LocalPvp, (1, 1), (1, 1), (1, 1), (1, 1), 1, 1, 11, 1, 2));
		this.moveBallUseCase.Execute(new MoveBallCommand(game.GameId, (1, 1)));
		GD.Print("Initialized and executed move ball use case successfully!");
	}
}
