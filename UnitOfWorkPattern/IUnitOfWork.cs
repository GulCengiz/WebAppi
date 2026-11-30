namespace WebAppi.UnitOfWorkPattern
{
    public interface IUnitOfWork : IDisposable
    {
        Task CompleteAsync();
    }
}
