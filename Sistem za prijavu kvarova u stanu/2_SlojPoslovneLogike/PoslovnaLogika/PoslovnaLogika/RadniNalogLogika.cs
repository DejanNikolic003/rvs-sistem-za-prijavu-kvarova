using System;
using System.Data;
using DBUtils;
using KlasePodataka;


namespace PoslovnaLogika
{
    public class RadniNalogLogika
    {
        private RadniNalogDBKlasa _baza;
        public RadniNalogLogika(string novaKonekcija) {
            KonekcijaKlasa konekcija = new KonekcijaKlasa(novaKonekcija);
            this._baza = new RadniNalogDBKlasa(konekcija, "RadniNalog");
        }
           
        public string OdrediPrioritet(string vrstaKvara)
        {
            if (string.IsNullOrWhiteSpace(vrstaKvara))
                throw new Exception("Vrsta kvara nije uneta.");

            WSKvar.PrioritetiKvarova servis = new WSKvar.PrioritetiKvarova();


            string prioritet = servis.DajPrioritet(vrstaKvara);

            return prioritet;
        }

        public bool DaLiJeIdValidan(int id)
        {
            if (id <= 0)
                throw new Exception("Neispravan ID.");

            return true;
        }

        public bool DaLiSuDatumiValidni(DateTime? datumOd, DateTime? datumDo)
        {
            if (datumOd.HasValue && datumDo.HasValue && datumOd > datumDo)
                throw new Exception("Datum OD ne može biti veći od datuma DO.");

            return true;
        }

        public bool DaLiJeServiserDodeljen(int idRadnogNaloga)
        {
            DataSet radniNalog = this._baza.DaLiJeServiserDodeljen(idRadnogNaloga);

            if (radniNalog.Tables.Count == 0 || radniNalog.Tables[0].Rows.Count == 0)
                return false;

            return radniNalog.Tables[0].Rows[0]["ServiserId"] != null;
        }
    }
}