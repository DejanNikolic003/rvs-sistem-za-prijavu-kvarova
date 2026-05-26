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
    public partial class PregledRadnihNaloga1 : System.Web.UI.Page
    {

        private string _stringKonekcije;
        private RadniNalogTabela _objekatTabele;
        protected void Page_Load(object sender, EventArgs e)
        {
            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            this._objekatTabele = new RadniNalogTabela(this._stringKonekcije);
            if (!IsPostBack)
            {
                 UcitajRadneNaloge();
            }
        }

       private void UcitajRadneNaloge()
        {
            if (Session["IdKorisnika"] == null)
            {
                Response.Redirect("../Autentikacija/Login.aspx");
                return;
            }

            int idKorisnika = Convert.ToInt32(Session["IdKorisnika"]);
            string uloga = Session["Uloga"].ToString();

            DataSet skupPodataka;

            if(uloga == "serviser")
            {
                skupPodataka = this._objekatTabele.DajSveRadneNaloge(); 
            } else
            {
                this._objekatTabele.IdKorisnika = idKorisnika;
                skupPodataka = this._objekatTabele.DajRadneNalogeKorisnika();
            }

            if (skupPodataka != null && skupPodataka.Tables.Count > 0)
            {
                RadniNaloziGridView.DataSource = skupPodataka.Tables[0];
                RadniNaloziGridView.DataBind();
            }
        }

        protected void RadniNaloziGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int indexReda = Convert.ToInt32(e.CommandArgument);
            int idRadnogNaloga = Convert.ToInt32(RadniNaloziGridView.DataKeys[indexReda].Value);

            switch (e.CommandName)
            {
                case "DodajStavke":
                    Response.Redirect("../Stavka/Unos.aspx?idRadnogNaloga=" + idRadnogNaloga);
                    break;
                case "ObrisiNalog":
                    this._objekatTabele.ObrisiRadniNalog(idRadnogNaloga);
                    UcitajRadneNaloge();
                    break;
                case "IzmeniNalog":
                    Response.Redirect("Izmena.aspx?idRadnogNaloga=" + idRadnogNaloga);
                    break;
                case "StampaNaloga":
                    Response.Redirect("StampaRadnogNaloga.aspx?idRadnogNaloga=" + idRadnogNaloga);
                    break;
                case "DodeliServisera":
                    this._objekatTabele.IdKorisnika = Convert.ToInt32(Session["IdKorisnika"]);
                    this._objekatTabele.DodeliServisera(idRadnogNaloga);

                    ScriptManager.RegisterStartupScript(
                        this,
                        this.GetType(),
                        "alert",
                        "alert('Serviser uspešno dodeljen!');",
                        true
                    );

                    UcitajRadneNaloge();
                    break;
            }

        }

           protected void FiltrirajButton_Click(object sender, EventArgs e)
           {
                if (Session["IdKorisnika"] == null)
                {
                    Response.Redirect("../Autentikacija/Login.aspx");
                    return;
                }

              string uloga = Session["Uloga"].ToString();
              int idKorisnika = int.Parse(Session["idKorisnika"].ToString());
              string stanAdresa = StanAdresaFilterBox.Text;
               DateTime? datumOd = null;
               DateTime? datumDo = null;

               if (!string.IsNullOrEmpty(DatumOdTextBox.Text))
                   datumOd = DateTime.Parse(DatumOdTextBox.Text);

               if (!string.IsNullOrEmpty(DatumDoTextBox.Text))
                   datumDo = DateTime.Parse(DatumDoTextBox.Text);


                if(uloga != "serviser")
                {
                    this._objekatTabele.IdKorisnika = idKorisnika;
                }


               DataSet skupPodataka = this._objekatTabele.FiltrirajRadneNaloge(datumOd, datumDo, stanAdresa);
               RadniNaloziGridView.DataSource = skupPodataka;
               RadniNaloziGridView.DataBind();
           }

        protected void RadniNaloziGridView_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            if (e.Row.DataItem == null)
                return;

            DataRowView red = e.Row.DataItem as DataRowView;
            if (red == null)
                return;

            Button dugme = e.Row.FindControl("DodeliServiseraDugme") as Button;
            if (dugme == null)
                return;

            if (red.Row.Table.Columns.Contains("ServiserId") && red["ServiserId"] == DBNull.Value)
            {
                dugme.Visible = true;
            }
            else
            {
                dugme.Visible = false;
            }
        }

        protected void ResetButton_Click(object sender, EventArgs e)
           {
               StanAdresaFilterBox.Text = "";
               DatumOdTextBox.Text = "";
               DatumDoTextBox.Text = "";

               UcitajRadneNaloge();
           }

        protected void StampaButton_Click(object sender, EventArgs e)
           {
            string stanAdresa = StanAdresaFilterBox.Text;
            string datumOd = DatumOdTextBox.Text;
            string datumDo = DatumDoTextBox.Text;

            if (string.IsNullOrWhiteSpace(stanAdresa) && string.IsNullOrWhiteSpace(datumOd) && string.IsNullOrWhiteSpace(datumDo))
                Response.Redirect("Stampa.aspx");


            Response.Redirect("Stampa.aspx?stanAdresa=" + stanAdresa + "&datumOd=" + datumOd + "&datumDo=" + datumDo);
        }

    }
}