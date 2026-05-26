using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KlasePodataka
{
    public class RadniNalogKlasa
    {
        private int _ID;
        private DateTime _DATUM_PRIJAVE;
        private string _STAN;
        private string _ADRESA;
        private string _OPIS;
        private string _PRIORITET;
        private string _STATUS;
        private int _KORISNIK_ID;
        private int _VRSTA_ID;
        private int _SERVISER_ID;
        public int Id
        {
            get { return _ID; }
            set { _ID = value; }
        }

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
            get { return _OPIS;  }
            set { _OPIS = value; }
        }

        public int KorisnikId
        {
            get { return _KORISNIK_ID; }
            set { _KORISNIK_ID = value; }
        }

        public int ServiserId
        {
            get { return _SERVISER_ID;  }
            set { _SERVISER_ID = value;  }
        }

        public int VrstaId
        {
            get { return _VRSTA_ID; }
            set { _VRSTA_ID = value; }
        }

        public RadniNalogKlasa()
        {
            _ID = 0;
            _DATUM_PRIJAVE = DateTime.Now;
            _STAN = "";
            _ADRESA = "";
            _PRIORITET = "";
            _STATUS = "";
            _OPIS = "";
            _KORISNIK_ID = 0;
            _SERVISER_ID = 0;
            _VRSTA_ID = 0;
        }
    }
}