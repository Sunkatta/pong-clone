namespace Pong.Application.Interfaces.UseCases
{
    using Pong.Application.UseCases;
    
    public interface IMovePlayerUseCase
    {
        public void Execute(MovePlayerCommand movePlayerCommand);
    }
}
