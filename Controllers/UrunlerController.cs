using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using WebAppi.DATA;
using WebAppi.Dto;
using WebAppi.MOSALS;
using WebAppi.RepositoryPattern;
using WebAppi.UnitOfWorkPattern;

namespace WebAppi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrunlerController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<Urunler> _urunlerRepository;
        private readonly IRepository<stok> _stokRepository;
        private readonly İlkWebAPIDbContex _dbContext;

        public UrunlerController(İlkWebAPIDbContex dbContext,
            IUnitOfWork unitOfWork,
            IRepository<Urunler> urunlerRepository,
            IRepository<stok> stokRepository)


        {
            _dbContext = dbContext;
            _unitOfWork = unitOfWork;
            _urunlerRepository = urunlerRepository;
            _stokRepository = stokRepository;
        }
        [HttpPost]
        public async Task<IActionResult> urunlerEkle(UrunlerDto urunler)
        {
            if (urunler == null)
            {
                return BadRequest();
            }

            Urunler urun = new Urunler
            {
                UrunAdi = urunler.UrunAdi,
                KategorId = urunler.KategoriId
            };

            await _urunlerRepository.AddAsync(urun);
            await _unitOfWork.CompleteAsync();

            stok stok = new stok
            {
                stok_id = urun.UrunId,
                urun_adi = "test stok",
                IslemTarihi = DateTime.Now,
                stok_miktari = 10
            };

            await _stokRepository.AddAsync(stok);
            await _unitOfWork.CompleteAsync();

            return Ok(urunler);
           
        }

    }
    }


       
    

   




