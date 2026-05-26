using System.Data;
using System.Data.SqlClient;

namespace KlasePodataka
{
    public class ViewRadniNalogDBKlasa
    {
        private string _stringKonekcije;

        public string StringKonekcije
        {
            get { return _stringKonekcije; }
        }

        public ViewRadniNalogDBKlasa(string noviStringKonekcije)
        {
            this._stringKonekcije = noviStringKonekcije;
        }

        public DataSet DajSveRadneNaloge()
        {
            DataSet ds = new DataSet();

            SqlConnection konekcija = new SqlConnection(this._stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("SELECT * FROM vw_RadniNalogZaStampu", konekcija);
            komanda.CommandType = CommandType.Text;

            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = komanda;

            adapter.Fill(ds);

            konekcija.Close();
            konekcija.Dispose();

            return ds;
        }

        public DataSet DajSveRadneNalogeKorisnika(int korisnikId)
        {
            DataSet ds = new DataSet();

            using (SqlConnection konekcija = new SqlConnection(this._stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand(
                    "SELECT * FROM vw_RadniNalogZaStampu WHERE KorisnikId = @KorisnikId",
                    konekcija
                );

                komanda.CommandType = CommandType.Text;
                komanda.Parameters.AddWithValue("@KorisnikId", korisnikId);

                SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                adapter.Fill(ds);
            }

            return ds;
        }



        public DataSet DajRadniNalogZaStampu(int brojRadnogNaloga)
        {
            DataSet ds = new DataSet();

            SqlConnection konekcija = new SqlConnection(this._stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand(
                "SELECT * FROM vw_RadniNalogZaStampu WHERE BrojRadnogNaloga = @BrojRadnogNaloga",
                konekcija);

            komanda.CommandType = CommandType.Text;

            komanda.Parameters.Add("@BrojRadnogNaloga", SqlDbType.Int).Value = brojRadnogNaloga;

            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = komanda;

            adapter.Fill(ds);

            konekcija.Close();
            konekcija.Dispose();

            return ds;
        }
    }
}