using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using PrezentacionaLogika;
using System.Configuration;
namespace KorisnickiInterfejs
{
    public partial class Stampa : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private RadniNalogTabela _objekatTabele;
        protected void Page_Load(object sender, EventArgs e)
        {
            this._stringKonekcije = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            this._objekatTabele = new RadniNalogTabela(this._stringKonekcije);
            if (!IsPostBack)
                NapuniGrid();

        }

      private void NapuniGrid()
        {
            if (Session["IdKorisnika"] == null)
            {
                Response.Redirect("../Autentikacija/Login.aspx");
                return;
            }

            int idKorisnika = Convert.ToInt32(Session["IdKorisnika"]);
            string uloga = Session["Uloga"].ToString();
            string stanAdresa = Request.QueryString["stanAdresa"];
            DateTime? datumOd = null;
            DateTime? datumDo = null;

            if (!string.IsNullOrEmpty(Request.QueryString["datumOd"]))
                datumOd = DateTime.Parse(Request.QueryString["datumOd"]);

            if (!string.IsNullOrEmpty(Request.QueryString["datumDo"]))
                datumDo = DateTime.Parse(Request.QueryString["datumDo"]);

            this._objekatTabele.IdKorisnika = idKorisnika;

            DataSet skupPodataka;

            if (!string.IsNullOrEmpty(stanAdresa) || datumOd != null || datumDo != null)
            {
                skupPodataka = this._objekatTabele.FiltrirajRadneNaloge(datumOd, datumDo, stanAdresa);
            }
            else
            {
                if (uloga == "serviser")
                {
                    skupPodataka = this._objekatTabele.DajSveRadneNaloge();
                }
                else
                {
                    skupPodataka = this._objekatTabele.DajRadneNalogeKorisnika();
                }
            }

            if (skupPodataka != null && skupPodataka.Tables.Count > 0)
            {
                NaloziGridView.DataSource = skupPodataka.Tables[0];
                NaloziGridView.DataBind();
            }
        } 
    }
}