namespace In_MemoryDataEngine.Api.DTOs;

public class UpdateDto
{
    public QueryDto Condition { get; set; } = new();
    public string ColumnName { get; set; } = string.Empty;
    public object NewValue { get; set; } = new();
}
