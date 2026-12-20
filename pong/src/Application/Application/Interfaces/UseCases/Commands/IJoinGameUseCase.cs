namespace Pong.Application.Interfaces.UseCases
{
    using Pong.Application.UseCases;
    
    public interface IJoinGameUseCase
    {
        public void Execute(JoinGameCommand joinMatchCommand);
    }
}
