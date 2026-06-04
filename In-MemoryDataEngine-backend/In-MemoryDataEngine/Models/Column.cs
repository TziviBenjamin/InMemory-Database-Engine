namespace In_MemoryDataEngine.Models;

public enum DataType
{
    String,
    Integer,
    Boolean,
}

public class Column
{
    public string Name { get; set; }
    public DataType DataType { get; set; }
    public Column(string name, DataType dataType)
    {
        Name = name;
        DataType = dataType;
    }
}
