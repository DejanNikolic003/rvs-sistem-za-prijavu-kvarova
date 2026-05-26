using System.Data;
using System.Data.SqlClient;

namespace KlasePodataka
{
    public class SPRadniNalogDBKlasa
    {
        private string _stringKonekcije;

        public string StringKonekcije
        {
            get
            {
                return _stringKonekcije;
            }
        }

        public SPRadniNalogDBKlasa(string noviStringKonekcije)
        {
            this._stringKonekcije = noviStringKonekcije;
        }
        public bool DodajRadniNalog(RadniNalogKlasa noviRadniNalog)
        {
            bool uspeh = false;

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlCommand komanda = new SqlCommand("DodajRadniNalog", pomKonekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.AddWithValue("@Stan", noviRadniNalog.Stan);
            komanda.Parameters.AddWithValue("@Adresa", noviRadniNalog.Adresa);
            komanda.Parameters.AddWithValue("@Prioritet", noviRadniNalog.Prioritet);
            komanda.Parameters.AddWithValue("@Status", noviRadniNalog.Status);
            komanda.Parameters.AddWithValue("@Opis", noviRadniNalog.Opis);
            komanda.Parameters.AddWithValue("@KorisnikId", noviRadniNalog.KorisnikId);
            komanda.Parameters.AddWithValue("@VrstaId", noviRadniNalog.VrstaId);

            try
            {
                komanda.ExecuteNonQuery();
                uspeh = true;
            }
            catch
            {
                uspeh = false;
            }
            finally
            {
                pomKonekcija.Close();
                pomKonekcija.Dispose();
            }

            return uspeh;
        }

        public bool IzmeniRadniNalog(RadniNalogKlasa radniNalog)
        {
            bool uspeh = false;

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlCommand komanda = new SqlCommand("IzmeniRadniNalog", pomKonekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.AddWithValue("@Id", radniNalog.Id);
            komanda.Parameters.AddWithValue("@Stan", radniNalog.Stan);
            komanda.Parameters.AddWithValue("@Adresa", radniNalog.Adresa);
            komanda.Parameters.AddWithValue("@Prioritet", radniNalog.Prioritet);
            komanda.Parameters.AddWithValue("@Status", radniNalog.Status);
            komanda.Parameters.AddWithValue("@Opis", radniNalog.Opis);
            komanda.Parameters.AddWithValue("@VrstaId", radniNalog.VrstaId);

            try
            {
                komanda.ExecuteNonQuery();
                uspeh = true;
            }
            catch
            {
                uspeh = false;
            }
            finally
            {
                pomKonekcija.Close();
                pomKonekcija.Dispose();
            }

            return uspeh;
        }

        public bool ObrisiRadniNalog(int id)
        {
            bool uspeh = false;

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlCommand komanda = new SqlCommand("ObrisiRadniNalog", pomKonekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.AddWithValue("@Id", id);

            try
            {
                komanda.ExecuteNonQuery();
                uspeh = true;
            }
            catch
            {
                uspeh = false;
            }
            finally
            {
                pomKonekcija.Close();
                pomKonekcija.Dispose();
            }

            return uspeh;
        }

        public DataSet FiltrirajRadneNaloge(System.DateTime? datumOd, System.DateTime? datumDo, string stanAdresa, int idKorisnika = 0)
        {
            DataSet podaciDataSet = new DataSet();

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlCommand komanda = new SqlCommand("FiltrirajRadneNaloge", pomKonekcija);

            komanda.CommandType = CommandType.StoredProcedure;

            if (datumOd.HasValue)
                komanda.Parameters.AddWithValue("@DatumOd", datumOd.Value);
            else
                komanda.Parameters.AddWithValue("@DatumOd", null);

            if (datumDo.HasValue)
                komanda.Parameters.AddWithValue("@DatumDo", datumDo.Value);
            else
                komanda.Parameters.AddWithValue("@DatumDo", null);

            if (string.IsNullOrWhiteSpace(stanAdresa))
                komanda.Parameters.AddWithValue("@Pretraga", null);
            else
                komanda.Parameters.AddWithValue("@Pretraga", stanAdresa);

            if (idKorisnika == 0)
                komanda.Parameters.AddWithValue("@KorisnikId", null);
            else
                komanda.Parameters.AddWithValue("@KorisnikId", idKorisnika);

            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = komanda;

            adapter.Fill(podaciDataSet);

            pomKonekcija.Close();
            pomKonekcija.Dispose();

            return podaciDataSet;
        }


        public bool DodeliServiseraIPromeniStatus(int idRadnogNaloga, int serviserId, string status)
        {
            bool uspeh = false;

            SqlConnection pomKonekcija = new SqlConnection(this._stringKonekcije);
            pomKonekcija.Open();

            SqlTransaction transakcija = pomKonekcija.BeginTransaction();

            try
            {
                SqlCommand komanda = new SqlCommand(
                    "UPDATE RadniNalog SET ServiserId = @ServiserId, Status = @Status WHERE Id = @Id",
                    pomKonekcija,
                    transakcija
                );

                komanda.Parameters.AddWithValue("@ServiserId", serviserId);
                komanda.Parameters.AddWithValue("@Status", status);
                komanda.Parameters.AddWithValue("@Id", idRadnogNaloga);

                komanda.ExecuteNonQuery();

                transakcija.Commit();
                uspeh = true;
            }
            catch
            {
                transakcija.Rollback();
                uspeh = false;
            }
            finally
            {
                pomKonekcija.Close();
                pomKonekcija.Dispose();
            }

            return uspeh;
        }

    }
}