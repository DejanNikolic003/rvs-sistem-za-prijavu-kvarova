using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBUtils;
using System.Data;

namespace KlasePodataka
{
    public class KorisnikDBKlasa: TabelaKlasa
    {
        public KorisnikDBKlasa(KonekcijaKlasa novaKonekcija, string noviNazivTabele):base(novaKonekcija, noviNazivTabele) {}
        
        public DataSet DajSveKorisnike()
        {
            return this.DajPodatke("SELECT * FROM Korisnik");
        }

        public bool DodajNovogKorisnika(KorisnikKlasa noviKorisnickiObjekat)
        {
                string upit = "INSERT INTO Korisnik (Ime, Prezime, Email, Lozinka, Uloga) VALUES('"
          + noviKorisnickiObjekat.Ime + "', '"
          + noviKorisnickiObjekat.Prezime + "', '"
          + noviKorisnickiObjekat.Email + "', '"
          + noviKorisnickiObjekat.Lozinka + "', 'stanar')";

                return this.IzvrsiAzuriranje(upit);

        }

        public bool DaLiPostojiKorisnik(string email)
        {
            string upit = "SELECT * FROM Korisnik WHERE email = '" + email + "'";
            DataSet ds = this.DajPodatke(upit);
            return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0;
        }

        public bool VazeciKorisnik(string email, string lozinka)
        {
            string upit = "SELECT * FROM Korisnik WHERE email = '" + email + "' AND lozinka = '" + lozinka + "'";
            DataSet ds = this.DajPodatke(upit);
            return ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0;
        }


        public DataSet VracajKorisnikaPoEmail(string email)
        {
            string sql = "SELECT id AS IdKorisnika, CONCAT(Ime, ' ', Prezime) AS ImePrezime, uloga AS Uloga FROM Korisnik WHERE email = '" + email + "'";
            return this.DajPodatke(sql);
        }
    }
}
