namespace In_MemoryDataEngine.Models;

public class Table
{
    public string Name { get; set; }
    public Schema Schema { get; set; }
    public List<Row> Rows { get; set; } = new();

    public Table(string name, Schema schema)
    {
        Name = name;
        Schema = schema;
    }

    public Table Clone()
    {
        var newSchema = new Schema();
        foreach (var column in this.Schema.Columns)
        {
            newSchema.Columns.Add(new Column(column.Name, column.DataType));
        }
        
        var newTable = new Table(this.Name, newSchema);
     
        foreach (var row in this.Rows)
        {
            var newRow = new Row();

            foreach (var pair in row.Values)
            {
                newRow.Values[pair.Key] = pair.Value;
            }

            newTable.Rows.Add(newRow);
        }

        return newTable;
    }


    }
