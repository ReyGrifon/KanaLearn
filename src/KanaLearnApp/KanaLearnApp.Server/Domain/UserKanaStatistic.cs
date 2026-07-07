namespace KanaLearnApp.Server.Domain
{
    public class UserKanaStatistic
    {
        public Guid Id{ get; set; }
        public Guid UserId { get; private set; }

        public User? User { get; private set; }

        public int KanaId { get; private set; }

        public Kana? Kana { get; private set; }

        public int CorrectAnswers { get; private set; }

        public int WrongAnswers { get; private set; }

        public decimal Accuracy { get; private set; }

        public double AverageResponseTimeMs { get; private set; }

        public DateTime? LastReviewedAtUtc { get; private set; }
        private UserKanaStatistic()
        {
        }

        public UserKanaStatistic(Guid userId, int kanaId)
        {
            if (userId == Guid.Empty)
            {
                throw new ArgumentException("User id is required.", nameof(userId));
            }

            if (kanaId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(kanaId), "Kana id must be greater than zero.");
            }

            UserId = userId;
            KanaId = kanaId;
        }
        public void RegisterAnswer(bool isCorrect, int responseTimeMs, DateTime answeredAtUtc)
        {
            if (responseTimeMs < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(responseTimeMs), "Response time cannot be negative.");
            }

            var previousTotalAnswers = TotalAnswers;

            if (isCorrect)
            {
                CorrectAnswers++;
            }
            else
            {
                WrongAnswers++;
            }

            AverageResponseTimeMs = CalculateAverageResponseTime(previousTotalAnswers, responseTimeMs);
            Accuracy = CalculateAccuracy();
            LastReviewedAtUtc = answeredAtUtc;
        }

        private int TotalAnswers => CorrectAnswers + WrongAnswers;

        private double CalculateAverageResponseTime(int previousTotalAnswers, int responseTimeMs)
        {
            if (previousTotalAnswers == 0)
            {
                return responseTimeMs;
            }

            return ((AverageResponseTimeMs * previousTotalAnswers) + responseTimeMs) / TotalAnswers;
        }

        private decimal CalculateAccuracy()
        {
            if (TotalAnswers == 0)
            {
                return 0;
            }

            return Math.Round((decimal)CorrectAnswers / TotalAnswers * 100, 2);
        }
    }
}
