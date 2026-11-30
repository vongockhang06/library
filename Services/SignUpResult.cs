namespace library.Services
{
    public class SignUpResult
    {
        public bool Succeeded { get; private init; }

        public string Message { get; private init; } = "";

        public static SignUpResult Ok(string message)
            => new() { Succeeded = true, Message = message };

        public static SignUpResult Fail(string message)
            => new() { Succeeded = false, Message = message };
    }
}
