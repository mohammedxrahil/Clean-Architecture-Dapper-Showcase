using System;

namespace CodeShowcase.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<T> Repository<T>() where T : class;
        void Commit();
        void Rollback();
    }
}
