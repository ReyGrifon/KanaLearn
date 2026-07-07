using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KanaLearnApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kana",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Character = table.Column<string>(type: "TEXT", nullable: false),
                    Romaji = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    Group = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kana", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastSeenAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KanaStatistic",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    KanaId = table.Column<int>(type: "INTEGER", nullable: false),
                    CorrectAnswers = table.Column<int>(type: "INTEGER", nullable: false),
                    WrongAnswers = table.Column<int>(type: "INTEGER", nullable: false),
                    Accuracy = table.Column<decimal>(type: "TEXT", nullable: false),
                    AverageResponseTimeMs = table.Column<double>(type: "REAL", nullable: false),
                    LastReviewedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KanaStatistic", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KanaStatistic_Kana_KanaId",
                        column: x => x.KanaId,
                        principalTable: "Kana",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KanaStatistic_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Kana",
                columns: new[] { "Id", "Character", "Group", "Romaji", "Type" },
                values: new object[,]
                {
                    { 1, "あ", 1, "a", 1 },
                    { 2, "い", 1, "i", 1 },
                    { 3, "う", 1, "u", 1 },
                    { 4, "え", 1, "e", 1 },
                    { 5, "お", 1, "o", 1 },
                    { 6, "か", 2, "ka", 1 },
                    { 7, "き", 2, "ki", 1 },
                    { 8, "く", 2, "ku", 1 },
                    { 9, "け", 2, "ke", 1 },
                    { 10, "こ", 2, "ko", 1 },
                    { 11, "さ", 3, "sa", 1 },
                    { 12, "し", 3, "shi", 1 },
                    { 13, "す", 3, "su", 1 },
                    { 14, "せ", 3, "se", 1 },
                    { 15, "そ", 3, "so", 1 },
                    { 16, "た", 4, "ta", 1 },
                    { 17, "ち", 4, "chi", 1 },
                    { 18, "つ", 4, "tsu", 1 },
                    { 19, "て", 4, "te", 1 },
                    { 20, "と", 4, "to", 1 },
                    { 21, "な", 5, "na", 1 },
                    { 22, "に", 5, "ni", 1 },
                    { 23, "ぬ", 5, "nu", 1 },
                    { 24, "ね", 5, "ne", 1 },
                    { 25, "の", 5, "no", 1 },
                    { 26, "は", 6, "ha", 1 },
                    { 27, "ひ", 6, "hi", 1 },
                    { 28, "ふ", 6, "fu", 1 },
                    { 29, "へ", 6, "he", 1 },
                    { 30, "ほ", 6, "ho", 1 },
                    { 31, "ま", 7, "ma", 1 },
                    { 32, "み", 7, "mi", 1 },
                    { 33, "む", 7, "mu", 1 },
                    { 34, "め", 7, "me", 1 },
                    { 35, "も", 7, "mo", 1 },
                    { 36, "や", 8, "ya", 1 },
                    { 37, "ゆ", 8, "yu", 1 },
                    { 38, "よ", 8, "yo", 1 },
                    { 39, "ら", 9, "ra", 1 },
                    { 40, "り", 9, "ri", 1 },
                    { 41, "る", 9, "ru", 1 },
                    { 42, "れ", 9, "re", 1 },
                    { 43, "ろ", 9, "ro", 1 },
                    { 44, "わ", 10, "wa", 1 },
                    { 45, "を", 10, "wo", 1 },
                    { 46, "ん", 10, "n", 1 },
                    { 101, "ア", 1, "a", 2 },
                    { 102, "イ", 1, "i", 2 },
                    { 103, "ウ", 1, "u", 2 },
                    { 104, "エ", 1, "e", 2 },
                    { 105, "オ", 1, "o", 2 },
                    { 106, "カ", 2, "ka", 2 },
                    { 107, "キ", 2, "ki", 2 },
                    { 108, "ク", 2, "ku", 2 },
                    { 109, "ケ", 2, "ke", 2 },
                    { 110, "コ", 2, "ko", 2 },
                    { 111, "サ", 3, "sa", 2 },
                    { 112, "シ", 3, "shi", 2 },
                    { 113, "ス", 3, "su", 2 },
                    { 114, "セ", 3, "se", 2 },
                    { 115, "ソ", 3, "so", 2 },
                    { 116, "タ", 4, "ta", 2 },
                    { 117, "チ", 4, "chi", 2 },
                    { 118, "ツ", 4, "tsu", 2 },
                    { 119, "テ", 4, "te", 2 },
                    { 120, "ト", 4, "to", 2 },
                    { 121, "ナ", 5, "na", 2 },
                    { 122, "ニ", 5, "ni", 2 },
                    { 123, "ヌ", 5, "nu", 2 },
                    { 124, "ネ", 5, "ne", 2 },
                    { 125, "ノ", 5, "no", 2 },
                    { 126, "ハ", 6, "ha", 2 },
                    { 127, "ヒ", 6, "hi", 2 },
                    { 128, "フ", 6, "fu", 2 },
                    { 129, "ヘ", 6, "he", 2 },
                    { 130, "ホ", 6, "ho", 2 },
                    { 131, "マ", 7, "ma", 2 },
                    { 132, "ミ", 7, "mi", 2 },
                    { 133, "ム", 7, "mu", 2 },
                    { 134, "メ", 7, "me", 2 },
                    { 135, "モ", 7, "mo", 2 },
                    { 136, "ヤ", 8, "ya", 2 },
                    { 137, "ユ", 8, "yu", 2 },
                    { 138, "ヨ", 8, "yo", 2 },
                    { 139, "ラ", 9, "ra", 2 },
                    { 140, "リ", 9, "ri", 2 },
                    { 141, "ル", 9, "ru", 2 },
                    { 142, "レ", 9, "re", 2 },
                    { 143, "ロ", 9, "ro", 2 },
                    { 144, "ワ", 10, "wa", 2 },
                    { 145, "ヲ", 10, "wo", 2 },
                    { 146, "ン", 10, "n", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_KanaStatistic_KanaId",
                table: "KanaStatistic",
                column: "KanaId");

            migrationBuilder.CreateIndex(
                name: "IX_KanaStatistic_UserId",
                table: "KanaStatistic",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KanaStatistic");

            migrationBuilder.DropTable(
                name: "Kana");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
