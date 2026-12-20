namespace MaisSabor.Exception.ExceptionsBase;

public class ConflictException(string message) : MaisSaborBaseException(message)
{
    public override IList<string> GetErrorMessages() => [Message];
}
