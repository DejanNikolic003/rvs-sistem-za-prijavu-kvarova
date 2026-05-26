using System.Collections.Generic;
using System.Linq;

namespace KlasePodataka
{
    public class VrstaKvaraEFKlasa
    {
        private BazaContext _context;

        public VrstaKvaraEFKlasa(string connectionString)
        {
            _context = new BazaContext(connectionString);
        }

        public List<VrstaKvaraKlasa> DajSveVrste()
        {
            return _context.VrsteKvara.ToList();
        }

        public VrstaKvaraKlasa DajPoId(int id)
        {
            return _context.VrsteKvara.FirstOrDefault(x => x.IdVrste == id);
        }

        public void Dodaj(VrstaKvaraKlasa vrsta)
        {
            _context.VrsteKvara.Add(vrsta);
            _context.SaveChanges();
        }

        public void Obrisi(int id)
        {
            var entitet = _context.VrsteKvara.Find(id);
            if (entitet != null)
            {
                _context.VrsteKvara.Remove(entitet);
                _context.SaveChanges();
            }
        }
    }
}