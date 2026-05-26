using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//
using PrezentacionaLogika;
using System.Configuration;
using System.Data;
using System.Diagnostics;

namespace KorisnickiInterfejs
{
    public partial class Login1 : System.Web.UI.Page
    {
        private string _stringKonekcije;
        protected void Page_Load(object sender, EventArgs e) 
        {
            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
        }
                      
        protected void PrijavaButton_Click(object sender, EventArgs e)
        {
             FormaLogin loginObjekat = new FormaLogin(this._stringKonekcije);
            
             loginObjekat.Email = EmailTextBox.Text;
             loginObjekat.Lozinka = SifraTextBox.Text;
             bool pronadjenKorisnik = loginObjekat.VazeciKorisnik();

             if(pronadjenKorisnik) {
                DataSet ds = loginObjekat.VracajKorisnikaPoEmail();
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
             } else
            {
                lblStatus.Text = "Pogrešna email adresa ili lozinka!";
            }
        }

        protected void OdustaniButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }
    }
}