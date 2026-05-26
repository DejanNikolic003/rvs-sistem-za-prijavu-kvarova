using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PrezentacionaLogika;
using System.Configuration;
using System.Data;

namespace KorisnickiInterfejs
{
    public partial class Registracija1 : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private FormaRegistracija _registracijaObjekat;
        protected void Page_Load(object sender, EventArgs e)
        {
            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            this._registracijaObjekat = new FormaRegistracija(this._stringKonekcije);
        }

        protected void btnRegistracija_Click(object sender, EventArgs e) 
        {
            try
            {
                this._registracijaObjekat.Lozinka = SifraTextBox.Text;
                this._registracijaObjekat.Ime = ImeTextBox.Text;
                this._registracijaObjekat.Prezime = PrezimeTextBox.Text;
                this._registracijaObjekat.Email = EmailTextBox.Text;


                if (this._registracijaObjekat.DaLiPostojiKorisnik())
                {
                    lblStatus.Text = "Korisnik već postoji sa ovom email adresom!";
                    return;
                }
                

               bool korisnik = this._registracijaObjekat.DodajNovogKorisnika();
                bool pronadjenKorisnik = this._registracijaObjekat.VazeciKorisnik();


                      if (pronadjenKorisnik)
                      {
                          DataSet ds = this._registracijaObjekat.VracajKorisnikaPoEmail();
                          if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                          {
                              DataRow row = ds.Tables[0].Rows[0];

                              int IdKorisnika = Convert.ToInt32(row["IdKorisnika"]);
                              String nazivUloge = row["Uloga"].ToString();
                              String imePrezime = row["ImePrezime"].ToString();

                              Session.Add("IdKorisnika", IdKorisnika);
                              Session.Add("ImePrezime", imePrezime);
                              Session.Add("Uloga", nazivUloge);

                              Response.Redirect("../Pocetna.aspx");
                          }
                      }

            }
            catch (Exception error)
            {
                lblStatus.Text = error.Message;
            }
        }

        protected void OdustaniButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }
    }
}