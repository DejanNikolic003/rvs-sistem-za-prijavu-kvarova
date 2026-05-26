using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using PrezentacionaLogika;
using System.Data;

namespace KorisnickiInterfejs
{
    public partial class StavkaIzmena1 : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private FormaStavke _objekatForme;
        private int idStavke
        {
            get
            {
                return Convert.ToInt32(Request.QueryString["idStavke"]);
            }
        }

        private int idRadnogNaloga
        {
            get
            {
                return Convert.ToInt32(Request.QueryString["idRadnogNaloga"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Uloga"]?.ToString() != "serviser")
            {
                Response.Redirect("../RadniNalog/Lista.aspx");
                return;
            }

            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            this._objekatForme = new FormaStavke(this._stringKonekcije);

            if (!IsPostBack)
                UcitajStavku();

        }


       protected void SacuvajButton_Click(object sender, EventArgs e)
        {
            try
            {
                int kolicina = int.Parse(KolicinaTextBox.Text);
                decimal cena = decimal.Parse(CenaTextBox.Text);


                this._objekatForme.IdRadnogNaloga = idRadnogNaloga;
                this._objekatForme.NazivStavke = NazivStavkeTextBox.Text;
                this._objekatForme.Opis = OpisTextBox.Text;
                this._objekatForme.Kolicina = kolicina;
                this._objekatForme.Cena = cena;
                this._objekatForme.Ukupno = (kolicina * cena);


                bool uspesnoDodavanje = this._objekatForme.IzmeniStavku(idStavke);

                stLabel.Text = uspesnoDodavanje ? "Stavka je uspešno izmenjena." : "Došlo je do greške prilikom izmene stavke.";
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

        private void UcitajStavku()
        {
            DataSet skupPodataka = this._objekatForme.DajStavkuPoId(idStavke);

            if (skupPodataka != null && skupPodataka.Tables.Count > 0 && skupPodataka.Tables[0].Rows.Count > 0)
            {
                DataRow red = skupPodataka.Tables[0].Rows[0];

                NazivStavkeTextBox.Text = red["NazivStavke"].ToString();
                OpisTextBox.Text = red["Opis"].ToString();
                KolicinaTextBox.Text = red["Kolicina"].ToString();
                CenaTextBox.Text = red["Cena"].ToString();
            }
        }
    }
}