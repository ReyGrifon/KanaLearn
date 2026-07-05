namespace KanaLearnApp.Server.Domain
{
    public class User
    {
        public Guid Id { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        public DateTime LastSeenAtUtc { get; private set; }
        public ICollection<UserKanaStatistic> KanaStatistics { get; private set; } = new List<UserKanaStatistic>();
        private User()
        {
        }

        public User(DateTime createdAtUtc)
        {
            Id = Guid.NewGuid();
            CreatedAtUtc = createdAtUtc;
            LastSeenAtUtc = createdAtUtc;
        }
    }
}
