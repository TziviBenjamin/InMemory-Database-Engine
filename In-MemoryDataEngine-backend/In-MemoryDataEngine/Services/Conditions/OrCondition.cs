using In_MemoryDataEngine.Models;

namespace In_MemoryDataEngine.Services.Conditions
{
    public class OrCondition:ICondition

    {
        private readonly List <ICondition> conditions;
        public OrCondition(params ICondition[] conditions)
        {
            this.conditions = new List<ICondition>(conditions);
        }

        public bool Evaluate(Row row)
        {
            foreach(var condition in conditions)
            {
                if(condition.Evaluate(row))       
                    return true;      
            }
            return false;
        }

    }

 }

