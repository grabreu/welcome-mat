using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WelcomeMat.Email.Data;

namespace WelcomeMat.Email;

public sealed partial class EmailDispatcher(
    IEmailSender sender,
    EmailDbContext context,
    IOptions<EmailOptions> options,
    TimeProvider timeProvider,
    ILogger<EmailDispatcher> logger)
{
    private readonly EmailOptions _options = options.Value;

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var startOfDay = new DateTimeOffset(now.UtcDateTime.Date, TimeSpan.Zero);

        var sentToday = await context.SentEmails.CountAsync(x => x.SentAt >= startOfDay, cancellationToken);

        if (sentToday >= _options.DailyLimit)
        {
            LogDailyLimitReached(_options.DailyLimit);
            throw new EmailUnavailableException("The daily e-mail limit has been reached.");
        }

        try
        {
            await sender.SendAsync(message, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            LogSendFailed(exception);
            throw new EmailUnavailableException("The e-mail could not be sent.", exception);
        }

        context.SentEmails.Add(new SentEmail(message.To.ToLowerInvariant(), now));
        await context.SaveChangesAsync(cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Daily e-mail limit of {DailyLimit} reached")]
    private partial void LogDailyLimitReached(int dailyLimit);

    [LoggerMessage(Level = LogLevel.Error, Message = "E-mail could not be sent")]
    private partial void LogSendFailed(Exception exception);
}
