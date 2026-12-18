namespace WelcomeMat.Email;

public static class EmailTemplates
{
    public static EmailMessage SignInCode(string to, string code) => new(
        to,
        "Your Welcome Mat sign-in code",
        $"<p>Your sign-in code is <strong>{code}</strong>.</p>");
}
