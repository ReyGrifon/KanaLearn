namespace KanaLearnApp.Server.DTO.Training
{
    public class AnswerResponseDto
    {
        public bool Correct { get; set; }
        public string CorrectAnswer { get; set; } = string.Empty;
    }
}
