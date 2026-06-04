using In_MemoryDataEngine.Models;

namespace In_MemoryDataEngine.Services.Operations
{
    public class InsertOperation : DataOperation
    {
        private Database database;
        private string tableName;
        private Row row;
        public InsertOperation(Database database, string tableName, Row row)
        {
            this.database = database;
            this.tableName = tableName;
            this.row = row;
        }
        public override List<Row> Execute()
        {   
            var table =database.GetTable(tableName);
            if (table == null)
                throw new Exception($"Table {tableName} does not exist in database {database.Name}.");
            table.Rows.Add(row);
            database.Logger.Notify($"Inserted a new row into table {tableName} in database {database.Name}.");
            return new List<Row> { row };

        }
        public override void Validate()

        {   
            if (database == null)
                throw new Exception("Database cannot be null.");

            if (string.IsNullOrEmpty(tableName))
                throw new Exception("Table name cannot be null or empty.");

            if (row == null)
                throw new Exception("Row cannot be null.");

            var table = database.GetTable(tableName);
            if (table == null)
                throw new Exception($"Table {tableName} does not exist in database {database.Name}.");
            
            foreach (var column in table.Schema.Columns)
            {
                if (!row.Values.ContainsKey(column.Name))
                    throw new Exception($"Missing required column: {column.Name}");

                var value = row.Values[column.Name];
                bool validType = column.DataType switch
                {
                    DataType.Integer => value is int,
                    DataType.String => value is string,
                    DataType.Boolean => value is bool,
                    _ => false
                };

                if (!validType)
                    throw new Exception($"Column '{column.Name}' expects {column.DataType} but got {value?.GetType().Name}");
            }
        }

    }
}
