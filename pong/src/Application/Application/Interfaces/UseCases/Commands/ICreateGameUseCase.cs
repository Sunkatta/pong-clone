namespace Pong.Application.Interfaces.UseCases
{
    using Pong.Application.Models;
    using Pong.Application.UseCases;

    public interface ICreateGameUseCase
    {
        GameModel Execute(CreateGameCommand createGameCommand);
    }

}
