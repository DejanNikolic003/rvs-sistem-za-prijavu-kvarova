using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KlasePodataka
{
    [Table("VrstaKvara")]
    public class VrstaKvaraKlasa
    {
        [Key]
        [Column("id")]
        public int IdVrste { get; set; }

        [Column("NazivKvara")]
        public string NazivKvara { get; set; }

        public VrstaKvaraKlasa()
        {
            IdVrste = 0;
            NazivKvara = "";
        }
    }
}