using System.Data.Entity;

namespace KlasePodataka
{
    public class BazaContext : DbContext
    {
            public BazaContext(string connectionString)
                : base(connectionString)
            {
            }

            public DbSet<VrstaKvaraKlasa> VrsteKvara { get; set; }
    }
}