using KanaLearnApp.Server.Domain.Enums;

namespace KanaLearnApp.Server.Domain
{
    public class Kana
    {
        public int Id { get; set; }
        public string Character { get; private set; }
        public string Romaji { get; private set; }
        public KanaType Type { get; private set; }
        public KanaGroup Group { get; private set; }
        private Kana()
        {
        }

        public Kana(string character, string romaji, KanaType type, KanaGroup group, int displayOrder)
        {
            if (string.IsNullOrWhiteSpace(character))
            {
                throw new ArgumentException("Kana character is required.", nameof(character));
            }

            if (string.IsNullOrWhiteSpace(romaji))
            {
                throw new ArgumentException("Romaji is required.", nameof(romaji));
            }

            if (displayOrder <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(displayOrder), "Display order must be greater than zero.");
            }

            Character = character.Trim();
            Romaji = romaji.Trim().ToLowerInvariant();
            Type = type;
            Group = group;
        }
    }
}
