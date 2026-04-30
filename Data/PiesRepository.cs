using Domain;
using Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class PiesRepository : IPiesRepository
    {
        private readonly DbSchronisko _db;

        public PiesRepository(DbSchronisko db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Pies>> GetAll()
        {
            return await _db.Psy
                .FromSqlRaw("EXEC [dbo].[PobierzWolno]")
                .ToListAsync();
        }

        public async Task<Pies?> GetByID(int id)
        {
            return await _db.Psy.FindAsync(id);
        }

        public async Task Add(Pies pies)
        {
            if (pies != null)
            {
                await _db.Psy.AddAsync(pies);
                await _db.SaveChangesAsync();
            }
        }

        public async Task Update(Pies pies)
        {
            var piesFind = await _db.Psy.FindAsync(pies.PiesID);

            if (piesFind != null)
            {
                piesFind.Imie = pies.Imie;
                piesFind.Waga = pies.Waga;

                await _db.SaveChangesAsync();
            }
        }

        public async Task Delete(int id)
        {
            var piesObj = await _db.Psy.FindAsync(id);

            if (piesObj != null)
            {
                _db.Psy.Remove(piesObj);
                await _db.SaveChangesAsync();
            }
        }
    }
}
