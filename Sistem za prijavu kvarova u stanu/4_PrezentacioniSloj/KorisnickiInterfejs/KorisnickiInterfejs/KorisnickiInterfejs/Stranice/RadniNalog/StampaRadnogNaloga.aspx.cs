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
    public partial class RadniNalogStampa : System.Web.UI.Page
    {
        private string _stringKonekcije;
        private RadniNalogTabela _objekatTabele;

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
            this._objekatTabele = new RadniNalogTabela(this._stringKonekcije);
            if (!IsPostBack)
            {
                NapuniPolja();
            }
        }


        private void NapuniPolja()
        {
            DataSet radniNalog = this._objekatTabele.DajRadniNalogPoId(this.idRadnogNaloga);

            if (radniNalog.Tables.Count > 0 && radniNalog.Tables[0].Rows.Count > 0)
            {
                DataRow red = radniNalog.Tables[0].Rows[0];

                LabelBroj.Text = red["BrojRadnogNaloga"].ToString();
                LabelDatum.Text = Convert.ToDateTime(red["DatumPrijave"]).ToString("dd.MM.yyyy");
                LabelStan.Text = red["Stan"].ToString();
                LabelAdresa.Text = red["Adresa"].ToString();
                LabelStanari.Text = red["Stanar"].ToString();
                LabelVrsta.Text = red["VrstaKvara"].ToString();
                LabelPrioritet.Text = red["Prioritet"].ToString();
                LabelUkupno.Text = red["UkupnaCena"].ToString();
            }

            DataSet skupPodataka;
            skupPodataka = this._objekatTabele.DajStavkeRadnogNaloga(this.idRadnogNaloga);

            if (skupPodataka != null && skupPodataka.Tables.Count > 0)
            {
                NaloziGridView.DataSource = skupPodataka.Tables[0];
                NaloziGridView.DataBind();
            }
        }
    }
}