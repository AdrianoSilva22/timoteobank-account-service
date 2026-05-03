using MassTransit;
using Microsoft.EntityFrameworkCore;
using TimoteoBank.AccountService.Messaging.Events;
using TimoteoBank.AccountService.Entities;

namespace TimoteoBank.AccountService.Messaging.Consumers
{
    public class UserCreatedConsumer : IConsumer<UserCreatedEvent>
    {
        private readonly AccountDbContext _context;
        public UserCreatedConsumer(AccountDbContext context)
        {
            _context = context;
        }

        public async Task Consume(ConsumeContext<UserCreatedEvent> context)
        {
            var userId = context.Message.AuthUserId;

            var existingAccount = await _context.Accounts.
            AnyAsync(a => a.UserId == userId);

            if (existingAccount == true)
            {
                return;
            }

            var account = new Account(userId);

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();
        }
    }
}
