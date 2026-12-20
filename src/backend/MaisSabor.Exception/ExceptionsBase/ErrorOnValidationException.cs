namespace MaisSabor.Exception.ExceptionsBase;

public class ErrorOnValidationException(IList<string> errorMessages) : MaisSaborBaseException(string.Empty)
{
    private readonly IList<string> _errorMessages = errorMessages;

    public override IList<string> GetErrorMessages() => _errorMessages;
}
