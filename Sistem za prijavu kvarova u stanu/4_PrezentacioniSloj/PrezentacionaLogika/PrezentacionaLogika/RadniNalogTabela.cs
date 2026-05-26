using System;
using System.Data;
using DBUtils;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class RadniNalogTabela
    {
        private RadniNalogLogika _logika;
        private RadniNalogDBKlasa _baza;
        private SPRadniNalogDBKlasa _procedura;
        private ViewRadniNalogDBKlasa _pogled;
        private SPStavkaDBKlasa _stavkaProcedura;

        private int _ID_KORISNIKA;

        public int IdKorisnika
        {
            get { return _ID_KORISNIKA; }
            set { _ID_KORISNIKA = value; }
        }

        public RadniNalogTabela(string novaKonekcija)
        {
            this._logika = new RadniNalogLogika(novaKonekcija);
            this._procedura = new SPRadniNalogDBKlasa(novaKonekcija);
            this._baza = new RadniNalogDBKlasa(new KonekcijaKlasa(novaKonekcija), "RadniNalog");
            this._pogled = new ViewRadniNalogDBKlasa(novaKonekcija);
            this._stavkaProcedura = new SPStavkaDBKlasa(novaKonekcija);
        }

        public DataSet DajRadneNalogeKorisnika()
        {
            return this._pogled.DajSveRadneNalogeKorisnika(_ID_KORISNIKA);
        }

        public DataSet DajRadniNalogPoId(int idRadnogNaloga)
        {
            return this._pogled.DajRadniNalogZaStampu(idRadnogNaloga);
        }

        public DataSet DajSveRadneNaloge()
        {
          return this._pogled.DajSveRadneNaloge();
        }

        public DataSet FiltrirajRadneNaloge(DateTime? datumOd, DateTime? datumDo, string stanAdresa)
        {
           if (!this._logika.DaLiSuDatumiValidni(datumOd, datumDo))
                  return null;

           return this._procedura.FiltrirajRadneNaloge(datumOd, datumDo, stanAdresa, this.IdKorisnika);
        }

        public bool ObrisiRadniNalog(int idRadnogNaloga)
        {
             if (!this._logika.DaLiJeIdValidan(idRadnogNaloga))
                    return false;

             return this._procedura.ObrisiRadniNalog(idRadnogNaloga);
        } 

        public DataSet DajStavkeRadnogNaloga(int idRadnogNaloga)
        {
            return this._stavkaProcedura.DajStavkeZaRadniNalog(idRadnogNaloga);
        }

        public bool DodeliServisera(int idRadnogNaloga)
        {
            return this._procedura.DodeliServiseraIPromeniStatus(idRadnogNaloga, IdKorisnika, "Dodeljen");
        }

        public bool PromeniStatus(int idRadnogNaloga, string status)
        {
            return this._baza.PromeniStatus(idRadnogNaloga, status);
        }
    }
}