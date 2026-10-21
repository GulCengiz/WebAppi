using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppi.MOSALS
{
    public class kulanıcılar
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KulaniciId { get; set; }

        public string KulaniciAdi { get; set; }
        public string KulaniciSoyadi { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public  string Telefon { get; set; }
        public int Adres { get; set; }



    

    }
}
