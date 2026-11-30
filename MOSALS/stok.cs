using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppi.MOSALS
{
    public class stok
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int stok_id { get; set; }

        public string urun_adi { get; set; }

        public int kategori_id { get; set; }

        public int stok_miktari { get; set; }

        public decimal fiyat { get; set; }
        public DateTime IslemTarihi {  get; set; }
    }
}
