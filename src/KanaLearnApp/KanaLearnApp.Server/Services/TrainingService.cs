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
            var correct = string.Equals(userAnswer, kana.Romaji, StringComparison.Ordinal);

            var stat = await _context.KanaStatistic
                .FirstOrDefaultAsync(s => s.UserId == request.UserId && s.KanaId == request.KanaId, cancellationToken);

            if (stat == null)
            {
                stat = new UserKanaStatistic(request.UserId, request.KanaId);
                _context.KanaStatistic.Add(stat);
            }
            stat.RegisterAnswer(correct, 0, DateTime.UtcNow);

            await _context.SaveChangesAsync(cancellationToken);

            return new AnswerResponseDto
            {
                Correct = correct,
                CorrectAnswer = kana.Romaji
            };
        }
    }
}
