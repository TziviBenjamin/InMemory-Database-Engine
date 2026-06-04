using Microsoft.AspNetCore.Mvc;
using In_MemoryDataEngine.Models;
using In_MemoryDataEngine.Services;
using In_MemoryDataEngine.Services.Conditions;
using In_MemoryDataEngine.Services.Logger;

namespace In_MemoryDataEngine.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseController : ControllerBase
    {
        private readonly DatabaseClient _client;
        private readonly Database _database;
        private readonly LogerService _logger;

        public DatabaseController(DatabaseClient client, Database database, LogerService logger)
        {
            _client = client;
            _database = database;
            _logger = logger;
        }

        [HttpGet("logs")]
        public IActionResult GetLogs()
        {
            var logs = _logger.GetLogs();
            Console.WriteLine($"Returning {logs.Count} logs");
            return Ok(logs);
        }

        [HttpGet("tables")]
        public IActionResult GetTables()
        {
            var tables = _database.Tables.Keys.ToList();
            return Ok(tables);
        }

        [HttpGet("tables/{tableName}")]
        public IActionResult GetTable(string tableName)
        {
            try
            {
                var table = _database.GetTable(tableName);
                return Ok(new
                {
                    name = table.Name,
                    schema = table.Schema.Columns.Select(c => new { name = c.Name, dataType = c.DataType.ToString() }),
                    rows = table.Rows.Select(r => r.Values)
                });
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("tables")]
        public IActionResult CreateTable([FromBody] CreateTableRequest request)
        {
            try
            {
                var tableDefinition = new TableDefinition().AddName(request.Name);
                foreach (var column in request.Columns)
                {
                    var dataType = Enum.Parse<DataType>(column.DataType);
                    tableDefinition.AddColumn(column.Name, dataType);
                }
                var table = tableDefinition.FinalizeTable();
                _client.CreateTable(table);
                return Ok($"Table '{request.Name}' created successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("tables/{tableName}")]
        public IActionResult DeleteTable(string tableName)
        {
            try
            {
                _client.DeleteTable(tableName);
                return Ok($"Table '{tableName}' deleted successfully");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("tables/{tableName}/rows")]
        public IActionResult InsertRow(string tableName, [FromBody] InsertRowRequest request)
        {
            try
            {
                var table = _database.GetTable(tableName);
                var typedValues = new Dictionary<string, object>();
                
                foreach (var kvp in request.Values)
                {
                    var column = table.Schema.Columns.FirstOrDefault(c => c.Name == kvp.Key);
                    if (column == null)
                        throw new Exception($"Column '{kvp.Key}' not found in table");
                    
                    var value = kvp.Value;
                    if (value is System.Text.Json.JsonElement jsonElement)
                    {
                        value = column.DataType switch
                        {
                            DataType.Integer => jsonElement.GetInt32(),
                            DataType.String => jsonElement.GetString() ?? "",
                            DataType.Boolean => jsonElement.GetBoolean(),
                            _ => throw new Exception($"Unsupported data type: {column.DataType}")
                        };
                    }
                    typedValues[kvp.Key] = value;
                }
                
                var row = new Row { Values = typedValues };
                _client.Insert(tableName, row);
                return Ok("Row inserted successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("tables/{tableName}/query")]
        public IActionResult QueryRows(string tableName, [FromBody] QueryRequest request)
        {
            try
            {
                var condition = ParseCondition(tableName, request);
                var results = _client.Query(tableName, condition);
                return Ok(results.Select(r => r.Values));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("tables/{tableName}/rows")]
        public IActionResult UpdateRows(string tableName, [FromBody] UpdateRowRequest request)
        {
            try
            {
                var condition = ParseCondition(tableName, request.Condition);
                var newValue = ConvertValue(tableName, request.ColumnName, request.NewValue);
                _client.Update(tableName, condition, newValue, request.ColumnName);
                return Ok("Rows updated successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("tables/{tableName}/rows")]
        public IActionResult DeleteRows(string tableName, [FromBody] QueryRequest request)
        {
            try
            {
                var condition = ParseCondition(tableName, request);
                _client.Delete(tableName, condition);
                return Ok("Rows deleted successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("tables/{tableName}/clone")]
        public IActionResult CloneTable(string tableName)
        {
            try
            {
                var originalTable = _database.GetTable(tableName);
                var clonedTable = originalTable.Clone();
                clonedTable.Name = $"{tableName}_copy";
                _client.CreateTable(clonedTable);
                return Ok($"Table '{tableName}' cloned as '{clonedTable.Name}' successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private object ConvertValue(string tableName, string columnName, object value)
        {
            var table = _database.GetTable(tableName);
            var column = table.Schema.Columns.FirstOrDefault(c => c.Name == columnName);
            if (column == null)
                throw new Exception($"Column '{columnName}' not found");
            
            if (value is System.Text.Json.JsonElement jsonElement)
            {
                return column.DataType switch
                {
                    DataType.Integer => jsonElement.GetInt32(),
                    DataType.String => jsonElement.GetString() ?? "",
                    DataType.Boolean => jsonElement.GetBoolean(),
                    _ => throw new Exception($"Unsupported data type: {column.DataType}")
                };
            }
            return value;
        }

        private ICondition ParseCondition(string tableName, QueryRequest request)
        {
            if (request.Type == "Simple")
            {
                var op = Enum.Parse<Operator>(request.Operator);
                var value = ConvertValue(tableName, request.ColumnName, request.Value);
                return new SimpleCondition(request.ColumnName, op, value);
            }
            else if (request.Type == "And")
            {
                var conditions = request.Conditions.Select(c => ParseCondition(tableName, c)).ToArray();
                return new AndCondition(conditions[0], conditions[1]);
            }
            else if (request.Type == "Or")
            {
                var conditions = request.Conditions.Select(c => ParseCondition(tableName, c)).ToArray();
                return new OrCondition(conditions[0], conditions[1]);
            }
            throw new ArgumentException("Invalid condition type");
        }
    }

    public class CreateTableRequest
    {
        public string Name { get; set; } = string.Empty;
        public List<ColumnRequest> Columns { get; set; } = new();
    }

    public class ColumnRequest
    {
        public string Name { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;
    }

    public class InsertRowRequest
    {
        public Dictionary<string, object> Values { get; set; } = new();
    }

    public class QueryRequest
    {
        public string Type { get; set; } = string.Empty;
        public string ColumnName { get; set; } = string.Empty;
        public string Operator { get; set; } = string.Empty;
        public object Value { get; set; } = new();
        public List<QueryRequest> Conditions { get; set; } = new();
    }

    public class UpdateRowRequest
    {
        public QueryRequest Condition { get; set; } = new();
        public string ColumnName { get; set; } = string.Empty;
        public object NewValue { get; set; } = new();
    }

    public class CloneTableRequest
    {
        public string NewName { get; set; } = string.Empty;
    }
}