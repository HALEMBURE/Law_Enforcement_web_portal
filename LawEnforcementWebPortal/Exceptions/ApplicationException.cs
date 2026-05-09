namespace LawEnforcementWebPortal.Exceptions;

public class ApplicationException : Exception
{
    public ApplicationException(string message) : base(message) { }
    public ApplicationException(string message, Exception innerException) : base(message, innerException) { }
}

public class EntityNotFoundException : ApplicationException
{
    public EntityNotFoundException(string entityName, int id)
        : base($"{entityName} with ID {id} not found") { }
}

public class DuplicateEntityException : ApplicationException
{
    public DuplicateEntityException(string entityName, string field, string value)
        : base($"{entityName} with {field} '{value}' already exists") { }
}

public class ValidationException : ApplicationException
{
    public ValidationException(string message) : base(message) { }
}

public class AuthenticationException : ApplicationException
{
    public AuthenticationException(string message) : base(message) { }
}
