using Application.Interfaces.Repositories;

namespace Infrastructure.Common
{
    internal class InMemoryUnityOfWork : IUnityOfWork
    {
        public void Save()
        {
            // In-memory - nothing to do
        }
    }
}
