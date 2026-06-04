using In_MemoryDataEngine.Models;

namespace In_MemoryDataEngine.Services.Operations
{
    public class CreateTableOperation: DataOperation
    {
        private Database database;
        private Table table;        

        public CreateTableOperation(Database database, Table table)
        {
            this.database = database;
            this.table = table;
        }

        public override List<Row> Execute()
        {
            database.AddTable(table);
            database.Logger.Notify($"Created table {table.Name} in database {database.Name}."); 
            return new List<Row>(); 
        }
        public override void Validate()
        {
            if (database == null)
                throw new Exception("Database cannot be null.");
            if (table == null)
                throw new Exception("Table cannot be null.");
            if (string.IsNullOrEmpty(table.Name))
                throw new Exception("Table name cannot be null or empty.");
        }
    }
}
