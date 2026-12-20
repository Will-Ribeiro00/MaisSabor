namespace MaisSabor.Exception.ExceptionsBase;

public abstract class MaisSaborBaseException(string message) : SystemException(message)
{
    public abstract IList<string> GetErrorMessages();
}
