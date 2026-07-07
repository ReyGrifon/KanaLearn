namespace KanaLearnApp.Server.Domain
{
    public class User
    {
        public Guid Id { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime LastSeenAtUtc { get; set; }
        public ICollection<UserKanaStatistic> KanaStatistics { get; private set; } = new List<UserKanaStatistic>();
        public User()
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
