using RequestLoggingDemo.Api.Services.Interfaces;
namespace RequestLoggingDemo.Api.Services
{
    public sealed class LogWriterService : ILogWriterService
    {
        private readonly string _logsDirectory;

        private static readonly SemaphoreSlim
            _semaphore = new(1, 1);

        public LogWriterService()
        {
            _logsDirectory = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Logs");

            if (!Directory.Exists(_logsDirectory))
            {
                Directory.CreateDirectory(_logsDirectory);
            }
        }

        public async Task WriteLogAsync(string logMessage)
        {
            Console.WriteLine(logMessage);

            string fileName =
                $"log-{DateTime.UtcNow:yyyyMMdd}.txt";

            string filePath =
                Path.Combine(_logsDirectory, fileName);

            await _semaphore.WaitAsync();

            try
            {
                await File.AppendAllTextAsync(
                    filePath,
                    logMessage + Environment.NewLine);
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
