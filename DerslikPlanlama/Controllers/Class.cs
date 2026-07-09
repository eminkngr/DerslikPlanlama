
using DerslikPlanlama.Data;
using DerslikPlanlama.Services;
using Microsoft.AspNetCore.Mvc;

namespace DerslikPlanlama.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlanlamaController : ControllerBase
    {
        private readonly OkulContext _context;

        public PlanlamaController(OkulContext context)
        {
            _context = context;
        }

        // Frontend bu adrese POST isteği atacak: api/planlama/hazirla/1
        [HttpPost("hazirla/{donemId}")]
        public IActionResult ProgramiHazirla(int donemId)
        {
            try
            {
                var algoritma = new KararAlgoritmasi(_context);
                algoritma.DersProgramiHazirla(donemId);

                return Ok(new { basarili = true, mesaj = "Yay yay! Ders programı sıfır çakışmayla başarıyla hazırlandı." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { basarili = false, mesaj = "Motor çalışırken bir hata oluştu: " + ex.Message });
            }
        }
    }
}