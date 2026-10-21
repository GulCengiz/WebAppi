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
    }
}
