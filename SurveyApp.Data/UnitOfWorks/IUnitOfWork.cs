using SurveyApp.Core.Entities;
using SurveyApp.Data.Repositories.Abstractions;

namespace SurveyApp.Data.UnitOfWorks
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IRepository<T> GetRepository<T>() where T : class, IEntityBase, new();

        Task<int> SaveAsync();

        int Save();

    }
}
