using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using WebAppi.MOSALS;

namespace WebAppi.DATA
{
    public class İlkWebAPIDbContex: DbContext
    {
        public İlkWebAPIDbContex(DbContextOptions<İlkWebAPIDbContex> options) : base(options)
        {
           
        }
        public DbSet<WebAppi.MOSALS.kulanıcılar> Kulanıcılars {  get; set; }
        public DbSet<WebAppi.MOSALS.Kategoriler> Kategorilers { get; set; }
        public DbSet<WebAppi.MOSALS.Urunler >Urunlers { get; set; }
        public DbSet<WebAppi.MOSALS.stok> stoks { get; set; }
        public object Urunler { get; internal set; }
    }
}
