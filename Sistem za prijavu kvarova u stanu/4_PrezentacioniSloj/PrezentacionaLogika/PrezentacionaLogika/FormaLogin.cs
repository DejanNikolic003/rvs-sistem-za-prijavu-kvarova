using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBUtils;
using KlasePodataka;
using System.Data;

namespace PrezentacionaLogika
{
    public class FormaLogin
    {
        private KorisnikDBKlasa _baza;

        private String _EMAIL;
        private String _LOZINKA;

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

        public FormaLogin(String novaKonekcija)
        {
            this._baza = new KorisnikDBKlasa(new KonekcijaKlasa(novaKonekcija), "Korisnik");
        }

        public bool VazeciKorisnik()
        {
            return this._baza.VazeciKorisnik(_EMAIL, _LOZINKA);
        }

        public DataSet VracajKorisnikaPoEmail()
        {
            return this._baza.VracajKorisnikaPoEmail(_EMAIL);
        }

    }
}
