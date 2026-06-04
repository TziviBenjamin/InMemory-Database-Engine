using In_MemoryDataEngine.Models;
using In_MemoryDataEngine.Services.Conditions;

namespace In_MemoryDataEngine.Services.Operations
{
    public class QueryOperation : DataOperation
    {
        private Database database;
        private string tableName;
        private ICondition condition;
       
        public QueryOperation(Database database, string tableName, ICondition condition)
        {
            this.database = database;
            this.tableName = tableName;
            this.condition = condition;
        }
        public override List<Row> Execute()
        {
            Table table = database.GetTable(tableName);
            if (table == null)
                throw new Exception($"Table {tableName} does not exist in database {database.Name}.");
            return table.Rows.Where(row => condition.Evaluate(row)).ToList();
        }
        public override void Validate()
        {
            if (database == null)
                throw new ArgumentNullException(nameof(database));

            if (string.IsNullOrEmpty(tableName))
                throw new ArgumentException(
                    "Table name cannot be null or empty",
                    nameof(tableName));

            if (condition == null)
                throw new ArgumentNullException(nameof(condition));
        }
    }
}