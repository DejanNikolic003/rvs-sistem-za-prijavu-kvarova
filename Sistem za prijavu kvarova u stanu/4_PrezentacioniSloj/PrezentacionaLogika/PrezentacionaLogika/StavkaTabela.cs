using System;
using System.Data;
using DBUtils;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class StavkaTabela
    {
        private SPStavkaDBKlasa _stavkaProcedura;

        public StavkaTabela(string novaKonekcija)
        {
            this._stavkaProcedura = new SPStavkaDBKlasa(novaKonekcija);
        }

        public DataSet DajStavkeRadnogNaloga(int idRadnogNaloga)
        {
            return this._stavkaProcedura.DajStavkeZaRadniNalog(idRadnogNaloga);
        }

        public bool ObrisiStavku(int idStavke, int idRadnogNaloga)
        {
            return this._stavkaProcedura.ObrisiStavku(idStavke, idRadnogNaloga);
        }
    }
}