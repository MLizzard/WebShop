namespace Shop.Exceptions
{
    public class LoginException : Exception
    {
        public override string Message { get; }

        public LoginException(string message)
            : base(message)
        {
            Message = message;
        }
    }
}
