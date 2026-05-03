using MassTransit;

namespace TimoteoBank.AccountService.Messaging.Events
{
    [MessageUrn("user.created")]
    public record UserCreatedEvent(
        Guid AuthUserId
            );
}
