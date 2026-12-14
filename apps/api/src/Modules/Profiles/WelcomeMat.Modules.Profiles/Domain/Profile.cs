namespace WelcomeMat.Modules.Profiles.Domain;

public class Profile
{
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public Theme Theme { get; set; }
}
