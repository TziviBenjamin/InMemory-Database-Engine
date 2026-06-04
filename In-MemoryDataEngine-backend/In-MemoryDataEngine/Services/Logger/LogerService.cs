

namespace In_MemoryDataEngine.Services.Logger
{
    public class LogerService
    {
        private readonly List<ILogger> loggers = new();
        private readonly List<string> logs = new();
        
        public void Subscribe(ILogger logger)
        {
            loggers.Add(logger);
        }
        public void Unsubscribe(ILogger logger)
        {
            loggers.Remove(logger);
        }

        public void Notify(string message)
        {
            var logEntry = $"[{DateTime.Now:HH:mm:ss}] {message}";
            logs.Add(logEntry);
            foreach (var logger in loggers)
            {
                logger.Update(message);
            }
        }
        
        public List<string> GetLogs() => logs;
    }
}
