namespace MaisSabor.Exception.ExceptionsBase;

public class NotFoundException(string message) : MaisSaborBaseException(message)
{
    public override IList<string> GetErrorMessages() => [Message];
}
