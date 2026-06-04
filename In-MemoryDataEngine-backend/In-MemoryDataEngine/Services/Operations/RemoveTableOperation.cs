using In_MemoryDataEngine.Models;

namespace In_MemoryDataEngine.Services.Operations
{
    public class RemoveTableOperation: DataOperation
    {
        private Database database;
        private String  tableName;

        public RemoveTableOperation(Database database, String tableName)
        {
            this.database = database;
            this.tableName = tableName;
        }


        public override List<Row> Execute()
        { 
            database.RemoveTable(tableName);
            database.Logger.Notify($"Removed table {tableName} from database {database.Name}.");
            return new List<Row>();
        }

        public override void Validate()
        {

            if (database == null)
                throw new Exception("Database cannot be null.");

            if (tableName == null)
                throw new Exception("Table cannot be null.");
            
        }
    }
}
