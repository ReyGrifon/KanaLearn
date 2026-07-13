using KanaLearnApp.Server.Domain.Enums;
using KanaLearnApp.Server.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KanaLearnApp.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class KanaController : Controller
    {
        private readonly KanaService _kanaService;

        public KanaController(KanaService kanaService)
        {
            _kanaService = kanaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _kanaService.GetAllKanaAsync());
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kana = await _kanaService.GetKanaByIdAsync(id);

            if (kana == null)
                return NotFound();

            return Ok(kana);
        }
        [HttpGet("group/{group}")]
        public async Task<IActionResult> GetByGroup(KanaGroup group)
        {
            var kana = await _kanaService.GetKanaByGroupAsync(group);

            if (kana == null)
                return NotFound();

            return Ok(kana);
        }
        [HttpGet("type/{type}")]
        public async Task<IActionResult> GetByType(KanaType type)
        {
            var kana = await _kanaService.GetKanaByTypeAsync(type);

            if (kana == null)
                return NotFound();

            return Ok(kana);
        }
        [HttpGet("filter")]
        public async Task<IActionResult> Filter([FromQuery]List<KanaType> type, [FromQuery]List<KanaGroup> group)
        {
            var kanaList = await _kanaService.GetKanaByFilterAsync(type, group);
            if (kanaList == null || !kanaList.Any())
                return NotFound();
            return Ok(kanaList);
        }
    }
}
