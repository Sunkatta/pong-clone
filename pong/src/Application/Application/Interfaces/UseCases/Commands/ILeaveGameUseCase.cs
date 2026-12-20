namespace Pong.Application.Interfaces.UseCases
{
    using Pong.Application.UseCases;
    
    public interface ILeaveGameUseCase
    {
        public void Execute(LeaveGameCommand leaveGameCommand);
    }
}
