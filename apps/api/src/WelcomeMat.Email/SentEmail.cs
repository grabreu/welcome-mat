namespace WelcomeMat.Email;

public sealed class SentEmail(string recipient, DateTimeOffset sentAt)
{
    public const int MaxRecipientLength = 256;

    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public string Recipient { get; private set; } = recipient;
    public DateTimeOffset SentAt { get; private set; } = sentAt;
}
