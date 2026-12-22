namespace Pong.Application.Interfaces.UseCases
{
    using Pong.Application.UseCases;
    
    public interface IUpdateBallDirectionUseCase
    {
        public void Execute(UpdateBallDirectionCommand updateBallDirectionCommand);
    }
}
