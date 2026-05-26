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
    public partial class RadniNalogUnos1 : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private FormaRadnogNaloga _objekatForme;


        protected void Page_Load(object sender, EventArgs e)
        {
            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            this._objekatForme = new FormaRadnogNaloga(this._stringKonekcije);

            if (!IsPostBack)
            {
                UcitajVrste();
            }
        }

        protected void SacuvajButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["IdKorisnika"] == null)
                {
                    Response.Redirect("../Autentikacija/Login.aspx");
                    return;
                }
                int IdKorisnika = Convert.ToInt32(Session["IdKorisnika"]);

                string prioritet = this._objekatForme.OdrediPrioritet(VrstaKvaraDropDownList.SelectedItem.Text);

                this._objekatForme.Stan = StanTextBox.Text;
                this._objekatForme.Adresa = AdresaTextBox.Text;
                this._objekatForme.Opis = OpisTextBox.Text;
                this._objekatForme.VrstaId = int.Parse(VrstaKvaraDropDownList.SelectedValue);
                this._objekatForme.Prioritet = prioritet;
                this._objekatForme.KorisnikId = IdKorisnika;

                bool uspesnoDodavanje = this._objekatForme.KreirajRadniNalog();

                if (uspesnoDodavanje)
                {
                    stLabel.Text = "Uspešno ste prijavili kvar! Prioritet: " + prioritet + ".";
                    IsprazniPolja();
                }
                else
                {
                    stLabel.Text = "Došlo je do greške prilikom čuvanja radnog naloga.";
                }


            } catch (Exception error)
            {
                stLabel.Text = error.Message;
            }
        }
        protected void OdustaniButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("../Pocetna.aspx");
        }

        private void IsprazniPolja()
        {
            StanTextBox.Text = "";
            OpisTextBox.Text = "";
            AdresaTextBox.Text = "";
        }

        private void UcitajVrste()
        {
            DataSet ds = this._objekatForme.UcitajVrste();

            VrstaKvaraDropDownList.Items.Clear();

            VrstaKvaraDropDownList.DataSource = ds.Tables[0];
            VrstaKvaraDropDownList.DataTextField = "NazivKvara"; 
            VrstaKvaraDropDownList.DataValueField = "id"; 
            VrstaKvaraDropDownList.DataBind();

            VrstaKvaraDropDownList.Items.Insert(0, new ListItem("-- Izaberi --", ""));

            VrstaKvaraDropDownList.SelectedIndex = 0;
        }
    }
}