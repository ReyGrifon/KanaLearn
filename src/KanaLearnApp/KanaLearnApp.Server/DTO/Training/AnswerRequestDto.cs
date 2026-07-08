namespace KanaLearnApp.Server.DTO.Training
{
    public class AnswerRequestDto
    {
        public Guid UserId { get; set; }

        public int KanaId { get; set; }

        public string Answer { get; set; } = string.Empty;
    }
}
