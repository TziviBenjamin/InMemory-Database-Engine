namespace In_MemoryDataEngine.Api.DTOs;

public class QueryDto
{
    public string Type { get; set; } = "Simple"; // Simple, And, Or
    public string? ColumnName { get; set; }
    public string? Operator { get; set; } // Equal, GreaterThan, LessThan
    public object? Value { get; set; }
    public List<QueryDto>? Conditions { get; set; } // For And/Or conditions
}
