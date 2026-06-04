using In_MemoryDataEngine.Models;
using In_MemoryDataEngine.Services.Conditions;
using System.Diagnostics;

namespace In_MemoryDataEngine.Services.Operations
{
    public class DeleteOperation : DataOperation
    {
        private Database database;
        private ICondition condition;
        private string tableName;

        public DeleteOperation(Database database, string tableName, ICondition condition)
        {
            this.database = database;
            this.tableName = tableName;
            this.condition = condition;
        }

        public override List<Row> Execute()
        {
            var table = database.GetTable(tableName);
            if (table == null)
                throw new Exception($"Table {tableName} does not exist in database {database.Name}.");
            var rowsToDelete = table.Rows.Where(row => condition.Evaluate(row)).ToList();

            foreach (var row in rowsToDelete)
            {
                table.Rows.Remove(row);
            }
            database.Logger.Notify($"Deleted {rowsToDelete.Count} row(s) from table {tableName} in database {database.Name}.");
            return rowsToDelete;
        }
        public override void Validate()
        {
            if (database == null)
                throw new ArgumentNullException(nameof(database));

            if (string.IsNullOrEmpty(tableName))
                throw new ArgumentException("Table name cannot be null or empty",nameof(tableName));

            if (condition == null)
                throw new ArgumentNullException(nameof(condition));
        }
    }
}