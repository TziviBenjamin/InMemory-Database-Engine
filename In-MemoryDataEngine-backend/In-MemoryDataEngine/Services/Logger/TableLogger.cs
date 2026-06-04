namespace In_MemoryDataEngine.Services.Logger
{
    public class TableLogger:ILogger
    {
        public void Update(string message)
        {
            Console.WriteLine($"[TableLogger] {message}");
        }

    }
}
