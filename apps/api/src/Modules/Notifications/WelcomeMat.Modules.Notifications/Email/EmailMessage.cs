namespace WelcomeMat.Modules.Notifications.Email;

public record EmailMessage(string To, string Subject, string HtmlBody);
