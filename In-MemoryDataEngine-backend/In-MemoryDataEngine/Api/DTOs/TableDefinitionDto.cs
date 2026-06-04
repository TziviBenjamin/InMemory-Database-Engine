namespace In_MemoryDataEngine.Api.DTOs;

public class TableDefinitionDto
{
    public string Name { get; set; } = string.Empty;
    public List<ColumnDto> Columns { get; set; } = new();
}

public class ColumnDto
{
    public string Name { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
}
