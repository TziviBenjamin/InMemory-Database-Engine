using In_MemoryDataEngine.Models;
using In_MemoryDataEngine.Services.Conditions;

namespace In_MemoryDataEngine.Services.Operations
{
    public class UpdateOperation : DataOperation
    {
        private readonly Database database;
        private readonly string tableName;
        private readonly ICondition condition;
        private readonly object NewValue;
        private readonly string columnName;

        public UpdateOperation(Database database, string tableName, ICondition condition,object newValue, string columnName)
        {
            this.database = database;
            this.tableName = tableName;
            this.condition = condition;
            this.NewValue = newValue;
            this.columnName = columnName;
        }

        public override List<Row> Execute()
        {
            Table table = database.GetTable(tableName);
            List<Row> updatedRows = new List<Row>();
            foreach (Row row in table.Rows) {
                if (condition.Evaluate(row))
                {
                    row.Values[columnName] = NewValue;
                    updatedRows.Add(row);
                }
            }
            database.Logger.Notify($"Updated {updatedRows.Count} row(s) in table {tableName} in database {database.Name}.");
            return updatedRows;
        }
        
        public override void Validate()
        {
            if (database == null)
                throw new ArgumentNullException(nameof(database));
            if (string.IsNullOrEmpty(tableName))
                throw new ArgumentException("Table name cannot be null or empty",nameof(tableName));
            if (condition == null)
                throw new ArgumentNullException(nameof(condition));
            if (string.IsNullOrEmpty(columnName))
                throw new ArgumentException("Column name cannot be null or empty");

            var table = database.GetTable(tableName);
            var column = table.Schema.Columns.FirstOrDefault(c => c.Name == columnName);

            if (column == null)
                throw new Exception($"Column '{columnName}' does not exist in table '{tableName}'");

            bool validType = column.DataType switch
            {
                DataType.Integer => NewValue is int,
                DataType.String => NewValue is string,
                DataType.Boolean => NewValue is bool,
                _ => false
            };

            if (!validType)
                throw new Exception($"Column '{columnName}' expects {column.DataType} but got {NewValue?.GetType().Name}");
        }
    }
}