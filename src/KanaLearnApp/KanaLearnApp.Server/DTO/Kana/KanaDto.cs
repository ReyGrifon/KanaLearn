using KanaLearnApp.Server.Domain.Enums;

namespace KanaLearnApp.Server.DTO.Kana
{
    public class KanaDto
    {
        public int Id { get; set; }

        public string Character { get; set; } = string.Empty;

        public string Romaji { get; set; } = string.Empty;

        public KanaType Type { get; set; }

        public KanaGroup Group { get; set; }
    }
}
