namespace TimoteoBank.AccountService.Entities
{
    public class Account
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public decimal Balance { get; private set; }
        public AccountStatus Status { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        protected Account() { }

        public Account(Guid userId)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            Balance = 0m;
            Status = AccountStatus.Active;
            CreatedAt = DateTimeOffset.UtcNow;
        }
    }

}
