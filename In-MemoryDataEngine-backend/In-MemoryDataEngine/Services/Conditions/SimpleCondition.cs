using In_MemoryDataEngine.Models;

namespace In_MemoryDataEngine.Services.Conditions
{
    public class SimpleCondition : ICondition
    {
     
        private string columnName;
        private object value;
        private Operator operatorType;


        public SimpleCondition(string columnName, Operator operatorType, object value)
        {
            this.columnName = columnName;
            this.operatorType = operatorType;
            this.value = value;
        }

        public bool Evaluate(Row row)
        {
            if (!row.Values.ContainsKey(columnName))
                throw new Exception($"Column {columnName} does not exist in the row.");

            var rowValue = row.Values[columnName];


            switch (operatorType)
            {
                case Operator.Equal:
                    return rowValue.Equals(value);
                case Operator.NotEqual:
                    return !rowValue.Equals(value);
                case Operator.GreaterThan:
                    return (int)rowValue > (int)value;
                case Operator.LessThan:
                    return (int)rowValue < (int)value;
                case Operator.GreaterOrEqual:
                    return (int)rowValue >= (int)value;
                case Operator.LessOrEqual:
                    return (int)rowValue <= (int)value;
                default:
                    throw new Exception("Unsupported operator");
            }
        }
    }
}



