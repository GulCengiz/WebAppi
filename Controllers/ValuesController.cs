using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppi.DATA;
using WebAppi.MOSALS;
using WebAppi.RepositoryPattern;

namespace WebAppi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {

        private readonly IRepository<Kategoriler> _kategorilerRepository;
        private readonly İlkWebAPIDbContex _dbContex;

        public ValuesController(İlkWebAPIDbContex contex,
            IRepository<Kategoriler> kategorilerRepository)
        {
            _dbContex = contex;
            _kategorilerRepository = kategorilerRepository;
        }
        [HttpPost]
        public async Task<IActionResult> KategoriEkle(Kategoriler Kategori)
        {
            if (Kategori == null)
            {
                return BadRequest();
            }

            await _kategorilerRepository.AddAsync(Kategori);
            await _dbContex.SaveChangesAsync();

            return Ok(Kategori);
        }
        [HttpGet]
        public async Task<IActionResult> KategoriGetir()
        {

            var kategoriler = await _kategorilerRepository
                .GetAll()
                .ToListAsync();

            return Ok(kategoriler);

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
            var kategoriDb = await _kategorilerRepository
                .GetByIdAsync(KategoriId);
            if (kategoriDb == null)
            {
                return NotFound();
            }
            kategoriDb.KategoriAdi = guncelleKategori.KategoriAdi;
            await _dbContex.SaveChangesAsync();
            return Ok(kategoriDb);
        }
        [HttpDelete]
        public async Task<IActionResult> kategoriSil(int KategoriId)
        {
            var kategori = await _kategorilerRepository.GetByIdAsync(KategoriId);
            if (kategori == null)
            {
                return NotFound();
            }
            _kategorilerRepository.Delete(kategori);
            await _dbContex.SaveChangesAsync();
            return Ok(kategori);
        }
    }
}

