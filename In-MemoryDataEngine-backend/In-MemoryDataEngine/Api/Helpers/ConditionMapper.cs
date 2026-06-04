using In_MemoryDataEngine.Api.DTOs;
using In_MemoryDataEngine.Services.Conditions;

namespace In_MemoryDataEngine.Api.Helpers;

public static class ConditionMapper
{
    public static ICondition MapToCondition(QueryDto queryDto)
    {
        if (queryDto.Type == "Simple")
        {
            var op = queryDto.Operator switch
            {
                "Equal" => Operator.Equal,
                "NotEqual" => Operator.NotEqual,
                "GreaterThan" => Operator.GreaterThan,
                "LessThan" => Operator.LessThan,
                "GreaterOrEqual" => Operator.GreaterOrEqual,
                "LessOrEqual" => Operator.LessOrEqual,
                _ => throw new Exception($"Unknown operator: {queryDto.Operator}")
            };
            return new SimpleCondition(queryDto.ColumnName!, op, queryDto.Value!);
        }
        else if (queryDto.Type == "And")
        {
            var conditions = queryDto.Conditions!.Select(MapToCondition).ToArray();
            return new AndCondition(conditions);
        }
        else if (queryDto.Type == "Or")
        {
            var conditions = queryDto.Conditions!.Select(MapToCondition).ToArray();
            return new OrCondition(conditions);
        }
        throw new Exception($"Unknown condition type: {queryDto.Type}");
    }
}
