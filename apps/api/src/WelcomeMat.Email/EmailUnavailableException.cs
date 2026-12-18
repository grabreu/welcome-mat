namespace WelcomeMat.Email;

public sealed class EmailUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException);
