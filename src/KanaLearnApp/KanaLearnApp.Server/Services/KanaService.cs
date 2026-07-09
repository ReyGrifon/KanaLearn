using Microsoft.EntityFrameworkCore;
using KanaLearnApp.Server.Domain;
using KanaLearnApp.Server.Domain.Enums;

namespace KanaLearnApp.Server.Services
{
    public class KanaService
    {
        private readonly ApplicationContext _context;

        public KanaService(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<List<Kana>> GetAllKanaAsync(CancellationToken cancellationToken = default)
        {
            return await ((IQueryable<Kana>)_context.Kana).ToListAsync(cancellationToken);
        }
        public async Task<Kana?> GetKanaByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Kana.FindAsync(new object[] { id }, cancellationToken);
        }
        public async Task<List<Kana>> GetKanaByFilterAsync(KanaType kanaType, KanaGroup kanaGroup, CancellationToken cancellationToken = default)
        {
            return await _context.Kana
                .AsNoTracking()
                .Where(k => k.Type == kanaType && k.Group == kanaGroup)
                .ToListAsync(cancellationToken);
        }
        public async Task<List<Kana>> GetKanaByGroupAsync(KanaGroup kanaGroup, CancellationToken cancellationToken = default)
        {
            return await _context.Kana
                .AsNoTracking()
                .Where(k => k.Group == kanaGroup)
                .ToListAsync(cancellationToken);
        }
        public async Task<List<Kana>> GetKanaByTypeAsync(KanaType kanaType, CancellationToken cancellationToken = default)
        {
            return await _context.Kana
                .AsNoTracking()
                .Where(k => k.Type == kanaType)
                .ToListAsync(cancellationToken);
        }
    }
}
