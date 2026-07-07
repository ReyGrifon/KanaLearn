using KanaLearnApp.Server.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KanaLearnApp.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class KanaController : Controller
    {
        private readonly ApplicationContext _context;

        public KanaController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var kana = _context.Kana.ToList();

            return Ok(kana);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var kana = _context.Kana.Find(id);

            if (kana == null)
                return NotFound();

            return Ok(kana);
        }
        [HttpGet("type/{group}")]
        public IActionResult GetByGroup(KanaGroup group)
        {
            var kana = _context.Kana
                .Where(x => x.Group == group)
                .ToList();

            return Ok(kana);
        }
        [HttpGet("type/{type}")]
        public IActionResult GetByType(KanaType type)
        {
            var kana = _context.Kana
                .Where(x => x.Type == type)
                .ToList();

            return Ok(kana);
        }
        [HttpGet("filter")]
        public IActionResult Filter(KanaType type, KanaGroup group)
        {
            var kana = _context.Kana
                .Where(x => x.Type == type &&
                            x.Group == group)
                .ToList();

            return Ok(kana);
        }
    }
}
