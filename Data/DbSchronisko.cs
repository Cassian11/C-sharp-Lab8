using Microsoft.EntityFrameworkCore;
using Domain;

namespace Data {
        public class DbSchronisko : DbContext {
                public DbSchronisko ( DbContextOptions<DbSchronisko> options )
                    : base( options ) {
                }

                public DbSet<Pies> Psy { get; set; }
        }
}
