namespace library.Services;   // ASSUMPTION: adjust the namespace to your project

public class UpdateResult
{
    public bool Succeeded { get; private init; }
    public string Message { get; private init; } = "";

    public static UpdateResult Ok(string message) => new() { Succeeded = true, Message = message };
    public static UpdateResult Fail(string message) => new() { Message = message };
}