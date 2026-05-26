using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PrezentacionaLogika;
using System.Data;
namespace KorisnickiInterfejs
{
    public partial class RadniNalogIzmena1 : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private FormaRadnogNaloga _objekatForme;
        private StavkaTabela _stavkaTabela;
        private int idRadnogNaloga
        {
            get
            {
                return Convert.ToInt32(Request.QueryString["idRadnogNaloga"]);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            this._objekatForme = new FormaRadnogNaloga(this._stringKonekcije);
            this._stavkaTabela = new StavkaTabela(this._stringKonekcije);
            if (!IsPostBack)
            {
                UcitajVrste();
                UcitajRadniNalog();
                UcitajStavke();
            }
        }


        private void UcitajRadniNalog()
        {
            DataSet skupPodataka = this._objekatForme.DajRadniNalogPoId(idRadnogNaloga);

            if (skupPodataka.Tables[0].Rows.Count > 0)
            {
                DataRow red = skupPodataka.Tables[0].Rows[0];

                StanTextBox.Text = red["Stan"].ToString();
                AdresaTextBox.Text = red["Adresa"].ToString();
                OpisTextBox.Text = red["Opis"].ToString();
                VrstaKvaraDropDownList.SelectedValue = red["VrstaId"].ToString();

            }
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

                bool uspesnaIzmena = this._objekatForme.IzmeniRadniNalog(this.idRadnogNaloga);

                if (uspesnaIzmena)
                {
                    stLabel.Text = "Uspešno ste izmenili kvar! Novi prioritet: " + prioritet + ".";
                    IsprazniPolja();
                }
                else
                {

                    stLabel.Text = "Došlo je do greške prilikom čuvanja radnog naloga.";
                }


            }
            catch (Exception error)
            {
                stLabel.Text = error.Message;
            }
        }

        protected void OdustaniButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("Lista.aspx");
        }

        private void IsprazniPolja()
        {
            StanTextBox.Text = "";
            AdresaTextBox.Text = "";
            OpisTextBox.Text = "";
        }

        private void UcitajStavke()
        {
            DataSet skupPodataka = this._stavkaTabela.DajStavkeRadnogNaloga(idRadnogNaloga);

            if (skupPodataka != null && skupPodataka.Tables.Count > 0)
            {
                StavkeGridView.DataSource = skupPodataka.Tables[0];
                StavkeGridView.DataBind();
            }
        }

        protected void StavkeGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int indexReda = Convert.ToInt32(e.CommandArgument);
            int idStavke = Convert.ToInt32(StavkeGridView.DataKeys[indexReda].Value);

            switch (e.CommandName)
            {
                case "IzmeniStavku":
                    Response.Redirect("../Stavka/Izmena.aspx?idStavke=" + idStavke);
                    break;
                case "ObrisiStavku":
                   this._stavkaTabela.ObrisiStavku(idStavke, idRadnogNaloga);
                    UcitajStavke();
                    break;
            }
        }

        protected void StavkeGridView_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string uloga = Session["Uloga"]?.ToString();

                if (uloga != "serviser")
                {
                    Button btnIzmeni = (Button)e.Row.FindControl("IzmeniBtn");
                    Button btnObrisi = (Button)e.Row.FindControl("ObrisiBtn");

                    if (btnIzmeni != null) btnIzmeni.Visible = false;
                    if (btnObrisi != null) btnObrisi.Visible = false;
                }
            }
        }

    }
}