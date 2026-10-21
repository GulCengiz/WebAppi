using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppi.DATA;
using WebAppi.MOSALS;

namespace WebAppi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {


        private readonly İlkWebAPIDbContex _dbContex;

        public ValuesController(İlkWebAPIDbContex contex)
        {
            _dbContex = contex;
        }
        [HttpPost]
        public async Task<IActionResult> KategoriEkle(Kategoriler Kategori)
        {
            if (Kategori == null)
            {
                return BadRequest();
            }
            _dbContex.Kategorilers.Add(Kategori);
            await _dbContex.SaveChangesAsync();

            return Ok(Kategori);
        }
        [HttpGet]
        public async Task<IActionResult> KategoriGetir()
        {

            var kategori = await _dbContex.Kategorilers.ToListAsync();
            return Ok(kategori);

        }
        [HttpGet("getKategoriById")]
        public async Task<IActionResult> getKategoriById(int kategoriId)
        {
            var kategori = await _dbContex.Kategorilers.FindAsync(kategoriId);
            if (kategori == null)
            {
                return NotFound();
            }
            return Ok(kategori);

        }
        [HttpPut("{kategoriId}")]
        public async Task<IActionResult> KategpriGuncelle(int KategoriId, Kategoriler guncelleKategori)
        {
            if (KategoriId != guncelleKategori.KategoriId)
            {
                return BadRequest();
            }
            var kategoriDb = await _dbContex.Kategorilers.FindAsync(KategoriId);
            if (kategoriDb == null)
            {
                return NotFound();
            }
            kategoriDb.KategoriAdi = guncelleKategori.KategoriAdi;
            await _dbContex.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete]
        public async Task<IActionResult> kategoriSil(int KategoriId)
        {
            var kategoriDb = await _dbContex.Kategorilers.FindAsync(KategoriId);
            if(kategoriDb == null)
            {
                return NotFound();
            }
            _dbContex.Kategorilers.Remove(kategoriDb);
            await _dbContex.SaveChangesAsync();
            return Ok(kategoriDb);
        }
    }
}

