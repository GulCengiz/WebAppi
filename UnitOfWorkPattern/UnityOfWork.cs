using WebAppi.DATA;

namespace WebAppi.UnitOfWorkPattern
{
    public class UnityOfWork : IUnitOfWork
    {
        private readonly İlkWebAPIDbContex _context;
        public UnityOfWork(İlkWebAPIDbContex context)
        {
            _context = context;
        }
        public async Task CompleteAsync()
        {
            using(var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    await _context.SaveChangesAsync();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void Dispose()
        {
       _context.Dispose();
        }
    }
}
