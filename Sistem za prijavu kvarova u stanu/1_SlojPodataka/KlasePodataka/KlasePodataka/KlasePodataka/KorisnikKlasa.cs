using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KlasePodataka
{
    public class KorisnikKlasa
    {
        private string _IME;
        private string _PREZIME;
        private string _EMAIL;
        private string _LOZINKA;
        private string _ULOGA;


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

        public string Uloga
        {
            get { return _ULOGA; }
            set { _ULOGA = value; }
        }
        

        public KorisnikKlasa()
        {
            _IME = "";
            _PREZIME = "";
            _EMAIL = "";
            _LOZINKA = "";
            _ULOGA = "";
        }
    }
}
