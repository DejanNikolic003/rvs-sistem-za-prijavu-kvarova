using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DBUtils;
namespace KlasePodataka
{
    public class SPStavkaDBKlasa
    {
        private string  _stringKonekcije;

        public string StringKonekcije
        {
            get
            {
                return _stringKonekcije;
            }
        }

        public SPStavkaDBKlasa(string noviStringKonekcije)
        {
            this._stringKonekcije = noviStringKonekcije;
        }

        public bool DodajStavku(StavkaKlasa novaStavka)
        {
            bool uspeh = false;

            SqlConnection konekcija = new SqlConnection(this._stringKonekcije);
            konekcija.Open();

            SqlTransaction transakcija = konekcija.BeginTransaction();

            try
            {
                SqlCommand komanda = new SqlCommand("DodajStavku", konekcija, transakcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.AddWithValue("@NazivStavke", novaStavka.NazivStavke);
                komanda.Parameters.AddWithValue("@Opis", novaStavka.Opis);
                komanda.Parameters.AddWithValue("@Kolicina", novaStavka.Kolicina);
                komanda.Parameters.AddWithValue("@Cena", novaStavka.Cena);
                komanda.Parameters.AddWithValue("@Ukupno", novaStavka.Ukupno);
                komanda.Parameters.AddWithValue("@RadniNalogId", novaStavka.IdRadnogNaloga);

                komanda.ExecuteNonQuery();

                SqlCommand ukupnaCenaKomanda = new SqlCommand(@"
                    UPDATE RadniNalog
                    SET UkupnaCena =
                    (
                        SELECT ISNULL(SUM(Ukupno), 0)
                        FROM Stavka
                        WHERE RadniNalogId = @RadniNalogId
                    )
                    WHERE Id = @RadniNalogId
                ", konekcija, transakcija);

                ukupnaCenaKomanda.Parameters.AddWithValue("@RadniNalogId", novaStavka.IdRadnogNaloga);

                ukupnaCenaKomanda.ExecuteNonQuery();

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
                konekcija.Close();
                konekcija.Dispose();
            }

            return uspeh;
        }

        public bool IzmeniStavku(StavkaKlasa stavka)
        {
            bool uspeh = false;

            SqlConnection konekcija = new SqlConnection(this._stringKonekcije);
            konekcija.Open();

            SqlTransaction transakcija = konekcija.BeginTransaction();

            try
            {
                SqlCommand komanda = new SqlCommand("IzmeniStavku", konekcija, transakcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.AddWithValue("@StavkaId", stavka.IdStavka);
                komanda.Parameters.AddWithValue("@NazivStavke", stavka.NazivStavke);
                komanda.Parameters.AddWithValue("@Opis", stavka.Opis);
                komanda.Parameters.AddWithValue("@Kolicina", stavka.Kolicina);
                komanda.Parameters.AddWithValue("@Cena", stavka.Cena);
                komanda.Parameters.AddWithValue("@Ukupno", stavka.Ukupno);

                komanda.ExecuteNonQuery();

                SqlCommand ukupnaCenaKomanda = new SqlCommand(@"
                    UPDATE RadniNalog
                    SET UkupnaCena =
                    (
                        SELECT ISNULL(SUM(Ukupno), 0)
                        FROM Stavka
                        WHERE RadniNalogId = @RadniNalogId
                    )
                    WHERE Id = @RadniNalogId
                ", konekcija, transakcija);

                ukupnaCenaKomanda.Parameters.AddWithValue("@RadniNalogId", stavka.IdRadnogNaloga);

                ukupnaCenaKomanda.ExecuteNonQuery();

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
                konekcija.Close();
                konekcija.Dispose();
            }

            return uspeh;
        }

        public bool ObrisiStavku(int stavkaId, int radniNalogId)
        {
            bool uspeh = false;

            SqlConnection konekcija = new SqlConnection(this._stringKonekcije);
            konekcija.Open();

            SqlTransaction transakcija = konekcija.BeginTransaction();

            try
            {
                SqlCommand komanda = new SqlCommand("ObrisiStavku", konekcija, transakcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.AddWithValue("@StavkaId", stavkaId);

                komanda.ExecuteNonQuery();

                SqlCommand ukupnaCenaKomanda = new SqlCommand(@"
                    UPDATE RadniNalog
                    SET UkupnaCena =
                    (
                        SELECT ISNULL(SUM(Ukupno), 0)
                        FROM Stavka
                        WHERE RadniNalogId = @RadniNalogId
                    )
                    WHERE Id = @RadniNalogId
                ", konekcija, transakcija);

                ukupnaCenaKomanda.Parameters.AddWithValue("@RadniNalogId", radniNalogId);

                ukupnaCenaKomanda.ExecuteNonQuery();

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
                konekcija.Close();
                konekcija.Dispose();
            }

            return uspeh;
        }


        public DataSet DajStavkeZaRadniNalog(int radniNalogId)
        {
            DataSet ds = new DataSet();

            SqlConnection konekcija = new SqlConnection(this._stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("DajStavkeZaRadniNalog", konekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.AddWithValue("@RadniNalogId", radniNalogId);

            SqlDataAdapter adapter = new SqlDataAdapter(komanda);
            adapter.Fill(ds);

            konekcija.Close();
            konekcija.Dispose();

            return ds;
        }
    }
}
