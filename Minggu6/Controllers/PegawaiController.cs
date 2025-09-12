using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Minggu6.Data;
using Minggu6.Dtos.Pegawai;
using Minggu6.Mappers;

namespace Minggu6.Controllers
{

    [Route("api/[controller]")]
    [ApiController]

    public class PegawaiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PegawaiController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            var pegawais =  _context.Pegawais.ToList().Select(s => s.ToPegawaiDto());
            return Ok(new
            {
                status = true,
                message = "Pegawai berhasil diambil",
                Data = pegawais
            });
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var pegawai = _context.Pegawais.Find(id);
            if(pegawai == null) return NotFound();

            return Ok(pegawai.ToPegawaiDto());
        }

        [HttpPost]
        public IActionResult Create([FromBody] PegawaiCreateDto dto)
        {
            var formCreate = dto.ToPegawaiFromCreateDto();
            _context.Pegawais.Add(formCreate);
            _context.SaveChanges();
            return Ok(formCreate);


        }

    }
}
