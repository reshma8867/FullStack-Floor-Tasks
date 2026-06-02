namespace RequestLoggingDemo.Api.Services.Interfaces
{
    public interface ILogWriterService
    {
        Task WriteLogAsync(string logMessage);
    }
}
