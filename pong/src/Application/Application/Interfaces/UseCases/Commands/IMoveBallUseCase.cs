namespace Pong.Application.Interfaces.UseCases
{
    using Pong.Application.UseCases;
    
    public interface IMoveBallUseCase
    {
        public void Execute(MoveBallCommand moveBallCommand);
    }
}
