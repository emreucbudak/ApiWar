namespace ApiWar.Application.Exceptions
{
    public class MissedParameterException : Exception
    {
        public MissedParameterException() : base("Authentication Parametresi eksik! ")
        {
        }
    }
}
