using KanaLearnApp.Server.Domain;
using KanaLearnApp.Server.Domain.Enums;

namespace KanaLearnApp.Server
{
    public class KanaData
    {
        public static object[] GetKana()
        {
            return new object[]
            {
            new Kana(1, "あ", "a", KanaType.Hiragana, KanaGroup.A),
            new Kana(2, "い", "i", KanaType.Hiragana, KanaGroup.A),
            new Kana(3, "う", "u", KanaType.Hiragana, KanaGroup.A),
            new Kana(4, "え", "e", KanaType.Hiragana, KanaGroup.A),
            new Kana(5, "お", "o", KanaType.Hiragana, KanaGroup.A),

            new Kana(6, "か", "ka", KanaType.Hiragana, KanaGroup.K),
            new Kana(7, "き", "ki", KanaType.Hiragana, KanaGroup.K),
            new Kana(8, "く", "ku", KanaType.Hiragana, KanaGroup.K),
            new Kana(9, "け", "ke", KanaType.Hiragana, KanaGroup.K),
            new Kana(10, "こ", "ko", KanaType.Hiragana, KanaGroup.K),

            new Kana(11, "さ", "sa", KanaType.Hiragana, KanaGroup.S),
            new Kana(12, "し", "shi", KanaType.Hiragana, KanaGroup.S),
            new Kana(13, "す", "su", KanaType.Hiragana, KanaGroup.S),
            new Kana(14, "せ", "se", KanaType.Hiragana, KanaGroup.S),
            new Kana(15, "そ", "so", KanaType.Hiragana, KanaGroup.S),

            new Kana(16, "た", "ta", KanaType.Hiragana, KanaGroup.T),
            new Kana(17, "ち", "chi", KanaType.Hiragana, KanaGroup.T),
            new Kana(18, "つ", "tsu", KanaType.Hiragana, KanaGroup.T),
            new Kana(19, "て", "te", KanaType.Hiragana, KanaGroup.T),
            new Kana(20, "と", "to", KanaType.Hiragana, KanaGroup.T),

            new Kana(21, "な", "na", KanaType.Hiragana, KanaGroup.N),
            new Kana(22, "に", "ni", KanaType.Hiragana, KanaGroup.N),
            new Kana(23, "ぬ", "nu", KanaType.Hiragana, KanaGroup.N),
            new Kana(24, "ね", "ne", KanaType.Hiragana, KanaGroup.N),
            new Kana(25, "の", "no", KanaType.Hiragana, KanaGroup.N),

            new Kana(26, "は", "ha", KanaType.Hiragana, KanaGroup.H),
            new Kana(27, "ひ", "hi", KanaType.Hiragana, KanaGroup.H),
            new Kana(28, "ふ", "fu", KanaType.Hiragana, KanaGroup.H),
            new Kana(29, "へ", "he", KanaType.Hiragana, KanaGroup.H),
            new Kana(30, "ほ", "ho", KanaType.Hiragana, KanaGroup.H),

            new Kana(31, "ま", "ma", KanaType.Hiragana, KanaGroup.M),
            new Kana(32, "み", "mi", KanaType.Hiragana, KanaGroup.M),
            new Kana(33, "む", "mu", KanaType.Hiragana, KanaGroup.M),
            new Kana(34, "め", "me", KanaType.Hiragana, KanaGroup.M),
            new Kana(35, "も", "mo", KanaType.Hiragana, KanaGroup.M),

            new Kana(36, "や", "ya", KanaType.Hiragana, KanaGroup.Y),
            new Kana(37, "ゆ", "yu", KanaType.Hiragana, KanaGroup.Y),
            new Kana(38, "よ", "yo", KanaType.Hiragana, KanaGroup.Y),

            new Kana(39, "ら", "ra", KanaType.Hiragana, KanaGroup.R),
            new Kana(40, "り", "ri", KanaType.Hiragana, KanaGroup.R),
            new Kana(41, "る", "ru", KanaType.Hiragana, KanaGroup.R),
            new Kana(42, "れ", "re", KanaType.Hiragana, KanaGroup.R),
            new Kana(43, "ろ", "ro", KanaType.Hiragana, KanaGroup.R),

            new Kana(44, "わ", "wa", KanaType.Hiragana, KanaGroup.W),
            new Kana(45, "を", "wo", KanaType.Hiragana, KanaGroup.W),
            new Kana(46, "ん", "n", KanaType.Hiragana, KanaGroup.W),

            new Kana(101, "ア", "a", KanaType.Katakana, KanaGroup.A),
            new Kana(102, "イ", "i", KanaType.Katakana, KanaGroup.A),
            new Kana(103, "ウ", "u", KanaType.Katakana, KanaGroup.A),
            new Kana(104, "エ", "e", KanaType.Katakana, KanaGroup.A),
            new Kana(105, "オ", "o", KanaType.Katakana, KanaGroup.A),

            new Kana(106, "カ", "ka", KanaType.Katakana, KanaGroup.K),
            new Kana(107, "キ", "ki", KanaType.Katakana, KanaGroup.K),
            new Kana(108, "ク", "ku", KanaType.Katakana, KanaGroup.K),
            new Kana(109, "ケ", "ke", KanaType.Katakana, KanaGroup.K),
            new Kana(110, "コ", "ko", KanaType.Katakana, KanaGroup.K),

            new Kana(111, "サ", "sa", KanaType.Katakana, KanaGroup.S),
            new Kana(112, "シ", "shi", KanaType.Katakana, KanaGroup.S),
            new Kana(113, "ス", "su", KanaType.Katakana, KanaGroup.S),
            new Kana(114, "セ", "se", KanaType.Katakana, KanaGroup.S),
            new Kana(115, "ソ", "so", KanaType.Katakana, KanaGroup.S),

            new Kana(116, "タ", "ta", KanaType.Katakana, KanaGroup.T),
            new Kana(117, "チ", "chi", KanaType.Katakana, KanaGroup.T),
            new Kana(118, "ツ", "tsu", KanaType.Katakana, KanaGroup.T),
            new Kana(119, "テ", "te", KanaType.Katakana, KanaGroup.T),
            new Kana(120, "ト", "to", KanaType.Katakana, KanaGroup.T),

            new Kana(121, "ナ", "na", KanaType.Katakana, KanaGroup.N),
            new Kana(122, "ニ", "ni", KanaType.Katakana, KanaGroup.N),
            new Kana(123, "ヌ", "nu", KanaType.Katakana, KanaGroup.N),
            new Kana(124, "ネ", "ne", KanaType.Katakana, KanaGroup.N),
            new Kana(125, "ノ", "no", KanaType.Katakana, KanaGroup.N),

            new Kana(126, "ハ", "ha", KanaType.Katakana, KanaGroup.H),
            new Kana(127, "ヒ", "hi", KanaType.Katakana, KanaGroup.H),
            new Kana(128, "フ", "fu", KanaType.Katakana, KanaGroup.H),
            new Kana(129, "ヘ", "he", KanaType.Katakana, KanaGroup.H),
            new Kana(130, "ホ", "ho", KanaType.Katakana, KanaGroup.H),

            new Kana(131, "マ", "ma", KanaType.Katakana, KanaGroup.M),
            new Kana(132, "ミ", "mi", KanaType.Katakana, KanaGroup.M),
            new Kana(133, "ム", "mu", KanaType.Katakana, KanaGroup.M),
            new Kana(134, "メ", "me", KanaType.Katakana, KanaGroup.M),
            new Kana(135, "モ", "mo", KanaType.Katakana, KanaGroup.M),

            new Kana(136, "ヤ", "ya", KanaType.Katakana, KanaGroup.Y),
            new Kana(137, "ユ", "yu", KanaType.Katakana, KanaGroup.Y),
            new Kana(138, "ヨ", "yo", KanaType.Katakana, KanaGroup.Y),

            new Kana(139, "ラ", "ra", KanaType.Katakana, KanaGroup.R),
            new Kana(140, "リ", "ri", KanaType.Katakana, KanaGroup.R),
            new Kana(141, "ル", "ru", KanaType.Katakana, KanaGroup.R),
            new Kana(142, "レ", "re", KanaType.Katakana, KanaGroup.R),
            new Kana(143, "ロ", "ro", KanaType.Katakana, KanaGroup.R),

            new Kana(144, "ワ", "wa", KanaType.Katakana, KanaGroup.W),
            new Kana(145, "ヲ", "wo", KanaType.Katakana, KanaGroup.W),
            new Kana(146, "ン", "n", KanaType.Katakana, KanaGroup.W)
            };
        }
    }
}
