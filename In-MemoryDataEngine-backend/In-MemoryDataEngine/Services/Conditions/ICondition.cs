using In_MemoryDataEngine.Models;

namespace In_MemoryDataEngine.Services.Conditions
{
    public interface ICondition
    {
        
            bool Evaluate(Row row);
        
    }
}
