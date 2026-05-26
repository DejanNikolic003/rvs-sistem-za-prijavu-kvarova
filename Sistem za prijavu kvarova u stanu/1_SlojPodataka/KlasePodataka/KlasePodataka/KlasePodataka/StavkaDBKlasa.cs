using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using DBUtils;
using System.Data;
using System.Web;
namespace KlasePodataka
{
    public class StavkaDBKlasa: TabelaKlasa
    {
        public StavkaDBKlasa(KonekcijaKlasa novaKonekcija, string noviNazivTabele):base(novaKonekcija, noviNazivTabele) {}

        public DataSet DajSveStavke()
        {
            return this.DajPodatke("SELECT * FROM Stavka");
        }

        public DataSet DajStavkuPoId(int idStavke)
        {
            return this.DajPodatke("SELECT * FROM Stavka WHERE StavkaId = '" + idStavke + "'");
        }
    }
}
