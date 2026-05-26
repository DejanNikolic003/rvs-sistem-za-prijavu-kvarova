using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//
using DBUtils;
using System.Data;

namespace KlasePodataka
{
    public class RadniNalogDBKlasa : TabelaKlasa
    {
        public RadniNalogDBKlasa(KonekcijaKlasa novaKonekcija, string noviNazivTabele):base(novaKonekcija, noviNazivTabele) {}

        public DataSet DajSveRadneNaloge()
        {
            return this.DajPodatke("SELECT * FROM RadniNalog");
        }

        public DataSet DajSveRadneNalogeKorisnika(int idKorisnika)
        {
            return this.DajPodatke("SELECT * FROM RadniNalog WHERE KorisnikId = '" + idKorisnika + "'");
        }

        public DataSet DajRadniNalogPoId(int idRadnogNaloga)
        {
            return this.DajPodatke("SELECT * FROM RadniNalog WHERE id = '" + idRadnogNaloga + "'");
        }

        public DataSet DaLiJeServiserDodeljen(int idRadnogNaloga)
        {
            return this.DajPodatke(
                "SELECT ServiserId FROM RadniNalog WHERE id = '" + idRadnogNaloga + "'"
            );
        }

        public bool PromeniStatus(int idRadnogNaloga, string status)
        {
            return this.IzvrsiAzuriranje("UPDATE RadniNalog SET status = " + status + " WHERE Id = " + idRadnogNaloga);
        }
    }
}