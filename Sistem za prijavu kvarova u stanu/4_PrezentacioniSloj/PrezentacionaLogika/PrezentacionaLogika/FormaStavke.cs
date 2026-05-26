using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBUtils;
using KlasePodataka;
using PoslovnaLogika;
using System.Data;

namespace PrezentacionaLogika
{
    public class FormaStavke
    {
        private int _ID_RADNOG_NALOGA;
        private string _NAZIV_STAVKE;
        private string _OPIS;
        private int _KOLICINA;
        private decimal _CENA;
        private decimal _UKUPNO;

        private KonekcijaKlasa _konekcija;
        private SPStavkaDBKlasa _procedura;
        private RadniNalogLogika _logika;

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

        public FormaStavke(string novaKonekcija)
        {
            this._konekcija = new KonekcijaKlasa(novaKonekcija);
            this._procedura = new SPStavkaDBKlasa(novaKonekcija);
            this._logika = new RadniNalogLogika(novaKonekcija);
        }

        public bool DodajNovuStavku()
        {
            if (!this._logika.DaLiJeIdValidan(IdRadnogNaloga))
                return false;

            StavkaKlasa novaStavka = new StavkaKlasa();

            novaStavka.IdRadnogNaloga = IdRadnogNaloga;
            novaStavka.NazivStavke = NazivStavke;
            novaStavka.Opis = Opis;
            novaStavka.Kolicina = Kolicina;
            novaStavka.Cena = Cena;
            novaStavka.Ukupno = Ukupno;

            return this._procedura.DodajStavku(novaStavka);
        }

        public bool IzmeniStavku(int idStavke)
        {
            if (!this._logika.DaLiJeIdValidan(idStavke))
                return false;

            StavkaKlasa izmenjenaStavka = new StavkaKlasa();

            izmenjenaStavka.IdStavka = idStavke;
            izmenjenaStavka.IdRadnogNaloga = IdRadnogNaloga;
            izmenjenaStavka.NazivStavke = NazivStavke;
            izmenjenaStavka.Opis = Opis;
            izmenjenaStavka.Kolicina = Kolicina;
            izmenjenaStavka.Cena = Cena;
            izmenjenaStavka.Ukupno = Ukupno;

            return this._procedura.IzmeniStavku(izmenjenaStavka);
        }


       public DataSet DajStavkuPoId(int idStavke)
        {
            StavkaDBKlasa baza = new StavkaDBKlasa(this._konekcija, "Stavka");

            return baza.DajStavkuPoId(idStavke);
        }
    }
}
