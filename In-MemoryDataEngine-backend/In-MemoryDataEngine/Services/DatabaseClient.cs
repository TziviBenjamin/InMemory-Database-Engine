
using In_MemoryDataEngine.Models;
using In_MemoryDataEngine.Services.Conditions;
using In_MemoryDataEngine.Services.Operations;

namespace In_MemoryDataEngine.Services
{
    public class DatabaseClient
    {
        private readonly Database database;
        public DatabaseClient(Database database)
        {
            this.database = database;
        }

        public List<Row> Insert(string tableName, Row row)
        {
            var operation = new InsertOperation(database, tableName, row);
            return operation.Run();
        }
        
        public List<Row> Update(string tableName, ICondition condition, object newValue, string columnName)
        {
            var operation = new UpdateOperation(database, tableName, condition, newValue, columnName);
            return operation.Run();
        }
        public List<Row> Delete(string tableName, ICondition condition)
        {
            var operation = new DeleteOperation(database, tableName, condition);
            return operation.Run();
        }
        public List<Row> Query(string tableName, ICondition condition)
        {
            var operation = new QueryOperation(database, tableName, condition);
            return operation.Run();
        }
        public List<Row> CreateTable(Table table)
        {
            var operation = new CreateTableOperation(database, table);
            return operation.Run();
        }
        public List<Row> DeleteTable(string tableName)
        {
            var operation = new RemoveTableOperation(database, tableName);
            return operation.Run();

        }
    }
}