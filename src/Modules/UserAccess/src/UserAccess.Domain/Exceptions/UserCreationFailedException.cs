namespace UserAccess.Domain.Exceptions;

public class UserCreationFailedException(string message = "The creation of the user failed") 
    : Exception(message);