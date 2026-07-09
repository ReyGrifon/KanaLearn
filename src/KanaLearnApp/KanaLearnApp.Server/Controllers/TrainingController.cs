using KanaLearnApp.Server.DTO.Training;
using KanaLearnApp.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace KanaLearnApp.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TrainingController : Controller
    {
        private readonly TrainingService _trainingService;

        public TrainingController(TrainingService trainingService)
        {
            _trainingService = trainingService;
        }

        [HttpPost("answer")]
        public async Task<IActionResult> CheckAnswer([FromBody] AnswerRequestDto request)
        {
            var result = await _trainingService.CheckAnswerAsync(request);
            if (result == null)
                return NotFound();
            return Ok(result);
        }
    }
}
