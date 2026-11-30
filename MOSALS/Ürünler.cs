using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppi.MOSALS
{
    public class Urunler
    {
        [Key ,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public int KategorId { get; set; }
        public Kategoriler Kategorilers { get; set; }
    }
}
