using Domain;

namespace Interfaces
{
    public interface IPiesRepository
    {
        Task<IEnumerable<Pies>> GetAll();
        Task<Pies?> GetByID(int id);
        Task Add(Pies pies);
        Task Update(Pies pies);
        Task Delete(int id);
    }
}      
