using System;

namespace KlasePodataka
{
    public class StavkaKlasa
    {
        private int _ID_STAVKA;
        private int _ID_RADNOG_NALOGA;
        private string _NAZIV_STAVKE;
        private string _OPIS;
        private int _KOLICINA;
        private decimal _CENA;
        private decimal _UKUPNO;

        public int IdStavka
        {
            get { return _ID_STAVKA; }
            set { _ID_STAVKA = value; }
        }

        public int IdRadnogNaloga
        {
            get { return _ID_RADNOG_NALOGA; }
            set { _ID_RADNOG_NALOGA = value; }
        }

        public string NazivStavke
        {
            get { return _NAZIV_STAVKE; }
            set { _NAZIV_STAVKE = value; }
        }

        public string Opis
        {
            get { return _OPIS; }
            set { _OPIS = value; }
        }

        public int Kolicina
        {
            get { return _KOLICINA; }
            set { _KOLICINA = value; }
        }

        public decimal Cena
        {
            get { return _CENA; }
            set { _CENA = value; }
        }

        public decimal Ukupno
        {
            get { return _UKUPNO; }
            set { _UKUPNO = value; }
        }

        public StavkaKlasa()
        {
            _ID_STAVKA = 0;
            _ID_RADNOG_NALOGA = 0;
            _NAZIV_STAVKE = "";
            _OPIS = "";
            _KOLICINA = 0;
            _CENA = 0;
            _UKUPNO = 0;
        }
    }
}