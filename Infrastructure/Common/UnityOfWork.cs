using Application.Interfaces.Repositories;

namespace Infrastructure.Common
{
    internal class UnityOfWork: IUnityOfWork
    {
        private readonly IDatabaseContext _databaseContext;

        public UnityOfWork(IDatabaseContext databaseContext)
        {
                _databaseContext = databaseContext;
        }

        public void Save()
        {
            _databaseContext.Save();
        }
    }
}
