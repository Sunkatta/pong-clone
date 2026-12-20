namespace Pong.Application.Interfaces.UseCases
{
    public interface IGetBallDirectionQuery
    {
        public (float X, float Y) Execute(string gameId, string ballId);    
    }
}
