using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppi.MOSALS
{
    public class Kategoriler
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KategoriId{ get; set; }

        public string KategoriAdi { get; set; }
        public ICollection<Urunler> Urunlers { get; set; }

    }
}
