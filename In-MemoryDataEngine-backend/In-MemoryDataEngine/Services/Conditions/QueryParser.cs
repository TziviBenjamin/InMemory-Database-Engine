namespace In_MemoryDataEngine.Services.Conditions
{
    public static class QueryParser
    {
      
            public static Operator ParseOperator(string op)
            {
                return op switch
                {
                    "=" => Operator.Equal,
                    "!=" => Operator.NotEqual,
                    ">" => Operator.GreaterThan,
                    "<" => Operator.LessThan,
                    ">=" => Operator.GreaterOrEqual,
                    "<=" => Operator.LessOrEqual,
                    _ => throw new Exception("Unsupported operator")
                };
            }

            public static SimpleCondition Create(string columnName, string opString, object value)
            {
                var opEnum = ParseOperator(opString);
                return new SimpleCondition(columnName, opEnum, value);
            }
        }
    }

