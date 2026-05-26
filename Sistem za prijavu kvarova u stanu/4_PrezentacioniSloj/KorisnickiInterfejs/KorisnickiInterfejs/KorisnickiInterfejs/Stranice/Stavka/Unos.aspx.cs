using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class StavkaUnos1 : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private FormaStavke _objekatForme;
        private int idRadnogNaloga
        {
            get
            {
                return Convert.ToInt32(Request.QueryString["idRadnogNaloga"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if(Session["Uloga"]?.ToString() != "serviser")
            {
                Response.Redirect("../RadniNalog/Lista.aspx");
                return;
            }


            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            this._objekatForme = new FormaStavke(this._stringKonekcije);
        }

       protected void SacuvajButton_Click(object sender, EventArgs e) 
        {
            try
            {
                int kolicina = int.Parse(KolicinaTextBox.Text);
                int cena = int.Parse(CenaTextBox.Text);

                this._objekatForme.IdRadnogNaloga = idRadnogNaloga;
                this._objekatForme.NazivStavke = NazivStavkeTextBox.Text;
                this._objekatForme.Opis = OpisTextBox.Text;
                this._objekatForme.Kolicina = kolicina;
                this._objekatForme.Cena = cena;
                this._objekatForme.Ukupno = (kolicina * cena);


                bool uspesnoDodavanje = this._objekatForme.DodajNovuStavku();

                stLabel.Text = uspesnoDodavanje ? "Stavka je uspešno dodata." : "Došlo je do greške prilikom dodavanja stavka.";
            }
            catch (Exception ex)
            {
                stLabel.Text = ex.Message;
            }
        }

        protected void OdustaniButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("../RadniNalog/Lista.aspx");
        }
    }
}