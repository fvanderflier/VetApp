namespace UserAccess.Domain.Exceptions;

public class IncorrectUserCredentialsException(string message = "One or more of the provided credentials for the user are incorrect")
    : Exception(message);