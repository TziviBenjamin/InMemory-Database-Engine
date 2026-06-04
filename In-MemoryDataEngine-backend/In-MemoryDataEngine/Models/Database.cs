using In_MemoryDataEngine.Services.Logger;

namespace In_MemoryDataEngine.Models;

public class Database
{
    public string Name { get; set; }
    public LogerService Logger { get; set; } = new LogerService();
    public Dictionary< string, Table > Tables { get; set; } = new();
    
    public Database(string name)
    {
        Name = name;
    }

    public void AddTable(Table table)
    {
        if (!Tables.ContainsKey(table.Name))
            Tables.Add(table.Name, table);
        else
            throw new Exception($"Table {table.Name} already exists.");
    }

    public void RemoveTable(string tableName)
    {
        if (Tables.ContainsKey(tableName))
            Tables.Remove(tableName);
        else
            throw new Exception($"Table {tableName} not found.");
    }

    public Table GetTable(string tableName)
    {
        if (Tables.ContainsKey(tableName))
            return Tables[tableName];
        else
            throw new Exception($"Table {tableName} not found.");
    }
    
}
