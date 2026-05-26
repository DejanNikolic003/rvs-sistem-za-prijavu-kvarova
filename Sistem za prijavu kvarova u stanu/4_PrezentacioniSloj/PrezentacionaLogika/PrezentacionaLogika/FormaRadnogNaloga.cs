using System;
using DBUtils;
using KlasePodataka;
using PoslovnaLogika;
using System.Data;
using System.Collections.Generic;

namespace PrezentacionaLogika
{
    public class FormaRadnogNaloga
    {
        private RadniNalogLogika _logika;
        private KonekcijaKlasa _konekcijaKlasa;
        private SPRadniNalogDBKlasa _procedura;
        private RadniNalogDBKlasa _baza;

        private DateTime _DATUM_PRIJAVE;
        private string _STAN;
        private string _ADRESA;
        private string _OPIS;
        private string _PRIORITET;
        private string _STATUS;
        private int _KORISNIK_ID;
        private int _VRSTA_ID;

        public DateTime DatumPrijave
        {
            get { return _DATUM_PRIJAVE; }
            set { _DATUM_PRIJAVE = value; }
        }

        public string Stan
        {
            get { return _STAN; }
            set { _STAN = value; }
        }

        public string Adresa
        {
            get { return _ADRESA; }
            set { _ADRESA = value; }
        }

        public string Prioritet
        {
            get { return _PRIORITET; }
            set { _PRIORITET = value; }
        }

        public string Status
        {
            get { return _STATUS; }
            set { _STATUS = value; }
        }

        public string Opis
        {
            get { return _OPIS; }
            set { _OPIS = value; }
        }

        public int KorisnikId
        {
            get { return _KORISNIK_ID; }
            set { _KORISNIK_ID = value; }
        }

        public int VrstaId
        {
            get { return _VRSTA_ID; }
            set { _VRSTA_ID = value; }
        }

        public FormaRadnogNaloga(string novaKonekcija)
        {
            this._logika = new RadniNalogLogika(novaKonekcija);
            this._konekcijaKlasa = new KonekcijaKlasa(novaKonekcija);
            this._procedura = new SPRadniNalogDBKlasa(novaKonekcija);
            this._baza = new RadniNalogDBKlasa(new KonekcijaKlasa(novaKonekcija), "RadniNalog");
        }


        public string OdrediPrioritet(string vrstaKvara)
        {
            return this._logika.OdrediPrioritet(vrstaKvara);
        }

        public DataSet UcitajVrste()
        {
            VrstaKvaraEFKlasa vrstaKvara = new VrstaKvaraEFKlasa(this._konekcijaKlasa.DajStringKonekcije());
            List<VrstaKvaraKlasa> lista = vrstaKvara.DajSveVrste();

            DataSet ds = new DataSet();
            DataTable dt = new DataTable();

            dt.Columns.Add("id");
            dt.Columns.Add("NazivKvara");

            foreach (var item in lista)
            {
                dt.Rows.Add(item.IdVrste, item.NazivKvara);
            }

            ds.Tables.Add(dt);

            return ds;
        }

        public bool KreirajRadniNalog()
        {
            RadniNalogKlasa radniNalog = new RadniNalogKlasa();

            radniNalog.KorisnikId = this.KorisnikId;
            radniNalog.Opis = this.Opis;
            radniNalog.Stan = this.Stan;
            radniNalog.Adresa = this.Adresa;
            radniNalog.VrstaId = this.VrstaId;
            radniNalog.Prioritet = this.Prioritet;
            radniNalog.Status = "Novi";
            radniNalog.DatumPrijave = DateTime.Now;


            return this._procedura.DodajRadniNalog(radniNalog);
        }


       public bool IzmeniRadniNalog(int idRadnogNaloga)
        {
            if (!this._logika.DaLiJeIdValidan(idRadnogNaloga))
                return false;

            if (!this._logika.DaLiJeServiserDodeljen(idRadnogNaloga))
                return false;

            RadniNalogKlasa radniNalog = new RadniNalogKlasa();

            radniNalog.KorisnikId = this.KorisnikId;
            radniNalog.Opis = this.Opis;
            radniNalog.Stan = this.Stan;
            radniNalog.Adresa = this.Adresa;
            radniNalog.VrstaId = this.VrstaId;
            radniNalog.Prioritet = this.Prioritet;
            radniNalog.Status = "Novi";


            return this._procedura.IzmeniRadniNalog(radniNalog);
        }

        public DataSet DajRadniNalogPoId(int idRadnogNaloga)
        {
            if(!this._logika.DaLiJeIdValidan(idRadnogNaloga))
                return null;

            return this._baza.DajRadniNalogPoId(idRadnogNaloga);
        }


    }
}
