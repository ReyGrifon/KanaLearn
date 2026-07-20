namespace KanaLearnApp.Server.DTO.Training
{
    public class AnswerResponseDto
    {
        public bool isCorrect { get; set; }
        public string correctAnswer { get; set; } = string.Empty;
    }
}
