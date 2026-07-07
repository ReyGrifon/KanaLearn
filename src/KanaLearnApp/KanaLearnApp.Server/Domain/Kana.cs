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
        public Kana()
        {
        }

        public Kana(int id, string character, string romaji, KanaType type, KanaGroup group)
        {
            if (string.IsNullOrWhiteSpace(character))
            {
                throw new ArgumentException("Kana character is required.", nameof(character));
            }

            if (string.IsNullOrWhiteSpace(romaji))
            {
                throw new ArgumentException("Romaji is required.", nameof(romaji));
            }

            Id = id;
            Character = character.Trim();
            Romaji = romaji.Trim().ToLowerInvariant();
            Type = type;
            Group = group;
        }
    }
}
