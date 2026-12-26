namespace ApiWar.Application.Exceptions
{
    public class MissedTokenParameter : Exception
    {
        public MissedTokenParameter() : base("JWT TOKEN BULUNAMADI!")
        {
        }
    }
}
