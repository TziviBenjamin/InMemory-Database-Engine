using In_MemoryDataEngine.Models;

namespace In_MemoryDataEngine.Services.Conditions
{
    public class AndCondition : ICondition
    {
        private readonly List<ICondition> conditions;

        public AndCondition(params ICondition[] conditions)
        {
            this.conditions = new List<ICondition>(conditions);
        }

        public bool Evaluate(Row row)
        {
            foreach (var condition in conditions)
            {
                if (!condition.Evaluate(row))
                    return false;
            }
            return true;
        }
    }
}
