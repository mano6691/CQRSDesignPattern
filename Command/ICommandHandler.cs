namespace CQRSDesignPattern.Command
{
    public interface ICommandHandler<TCommand>
    {
        Task Handle(TCommand command);
    }
}
