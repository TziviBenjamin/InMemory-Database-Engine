using In_MemoryDataEngine.Models;

namespace In_MemoryDataEngine.Services.Operations
{
    abstract public class DataOperation
    {   public List<Row> Run()
        {
            Validate();
            return Execute();
        }
        public abstract List<Row> Execute();
        public abstract void Validate();
    }

}
