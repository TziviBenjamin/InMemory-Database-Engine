using In_MemoryDataEngine.Models;

namespace In_MemoryDataEngine.Services
{
    public class TableDefinition
    {
        private Table? table;
        private Schema? schema;

        public TableDefinition AddName(string name)
        {
           
            schema = new Schema();
            table = new Table(name, schema);
            return this;
        }

        public TableDefinition AddColumn(string nameColum, DataType dataType)
        {
            if (table == null)
                throw new Exception("StartTable must be called before adding columns.");
            table.Schema.Columns.Add(new Column(nameColum, dataType));
            return this;
        }

        public Table FinalizeTable()
        {
            if (table == null)
                throw new Exception("StartTable must be called before building the table.");

            return table;
        }
    }
}
