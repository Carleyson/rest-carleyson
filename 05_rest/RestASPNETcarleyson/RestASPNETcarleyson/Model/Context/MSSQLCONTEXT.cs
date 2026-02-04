using Microsoft.EntityFrameworkCore;

namespace RestASPNETcarleyson.Model.Context
{
    public class MSSQLCONTEXT : DbContext
    {
        public MSSQLCONTEXT(DbContextOptions<MSSQLCONTEXT> options) : base(options) {}
        public DbSet<Person> Persons { get; set; }
        public DbSet<Book> Books { get; set; }
    }
}
