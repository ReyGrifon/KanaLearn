using KanaLearnApp.Server.Domain;
using KanaLearnApp.Server.DTO.Training;
using Microsoft.EntityFrameworkCore;

namespace KanaLearnApp.Server.Services
{
    public class TrainingService
    {
        private readonly ApplicationContext _context;

        public TrainingService(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<AnswerResponseDto?> CheckAnswerAsync(AnswerRequestDto request, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var kana = await _context.Kana.FindAsync(new object[] { request.KanaId }, cancellationToken);
            if (kana == null)
            {
                return null;
            }

            var userAnswer = (request.Answer ?? string.Empty).Trim().ToLowerInvariant();
            var correct = string.Equals(request.Answer, kana.Romaji, StringComparison.OrdinalIgnoreCase);

            return new AnswerResponseDto
            {
                isCorrect = correct,
                correctAnswer = kana.Romaji
            };
        }
    }
}
