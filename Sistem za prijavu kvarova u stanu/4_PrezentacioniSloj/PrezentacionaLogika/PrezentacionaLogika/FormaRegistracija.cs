using System;
using DBUtils;
using KlasePodataka;
using System.Data;

namespace PrezentacionaLogika
{
    public class FormaRegistracija
    {
        private KorisnikDBKlasa _baza;

        private string _IME;
        private string _PREZIME;
        private String _EMAIL;
        private String _LOZINKA;

        public string Ime
        {
            get { return _IME; }
            set { _IME = value; }
        }

        public string Prezime
        {
            get { return _PREZIME; }
            set { _PREZIME = value; }
        }

        public string Email
        {
            get { return _EMAIL; }
            set { _EMAIL = value; }
        }

        public string Lozinka
        {
            get { return _LOZINKA; }
            set { _LOZINKA = value; }
        }

        public FormaRegistracija(String novaKonekcija)
        {
            this._baza = new KorisnikDBKlasa(new KonekcijaKlasa(novaKonekcija), "Korisnik");
        }

        public bool DodajNovogKorisnika()
        {
            try
            {
                KorisnikKlasa noviKorisnik = new KorisnikKlasa();

                noviKorisnik.Ime = this.Ime;
                noviKorisnik.Prezime = this.Prezime;
                noviKorisnik.Email = this.Email;
                noviKorisnik.Lozinka = this.Lozinka;

                return this._baza.DodajNovogKorisnika(noviKorisnik);
            } catch (Exception error)
            {
                throw error;
            }

        }


        public bool VazeciKorisnik()
        {
            return this._baza.VazeciKorisnik(_EMAIL, _LOZINKA);
        }

        public DataSet VracajKorisnikaPoEmail()
        {
            return this._baza.VracajKorisnikaPoEmail(_EMAIL); ;
        }


        public bool DaLiPostojiKorisnik()
        {
            return this._baza.DaLiPostojiKorisnik(_EMAIL);
        }

    }
}
