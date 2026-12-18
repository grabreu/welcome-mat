using System.ComponentModel.DataAnnotations;
using MailKit.Security;

namespace WelcomeMat.Email;

public sealed class EmailOptions
{
    public const string SectionName = "Email";

    [Required] public string Host { get; init; } = string.Empty;
    [Range(1, 65535)] public int Port { get; init; }
    public SecureSocketOptions Security { get; init; } = SecureSocketOptions.StartTls;
    [Required, EmailAddress] public string FromAddress { get; init; } = string.Empty;
    [Required] public string FromName { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    [Range(0, int.MaxValue)] public int DailyLimit { get; init; } = 50;
}
