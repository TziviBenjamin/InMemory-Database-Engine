# In-Memory Data Engine - Full Stack Application

## Backend (ASP.NET Core Web API)

### API Endpoints

#### Tables
- `GET /api/database/tables` - Get all table names
- `GET /api/database/tables/{tableName}` - Get table details with schema and rows
- `POST /api/database/tables` - Create a new table
- `DELETE /api/database/tables/{tableName}` - Delete a table

#### Rows
- `POST /api/database/tables/{tableName}/rows` - Insert a row
- `POST /api/database/tables/{tableName}/query` - Query rows with conditions
- `PUT /api/database/tables/{tableName}/rows` - Update rows
- `DELETE /api/database/tables/{tableName}/rows` - Delete rows

#### Other
- `POST /api/database/tables/{tableName}/clone` - Clone a table

### Running the Backend

```bash
cd "In-MemoryDataEngine\In-MemoryDataEngine"
dotnet run
```

The API will run on `http://localhost:5000`

## Frontend (Angular)

### Setup Angular Project

1. Install Angular CLI (if not installed):
```bash
npm install -g @angular/cli
```

2. Create new Angular project:
```bash
cd angular-client
ng new database-client --routing=false --style=css
cd database-client
```

3. Copy the provided files:
   - `database.service.ts` → `src/app/`
   - `database.component.ts` → `src/app/`
   - `database.component.html` → `src/app/`
   - `database.component.css` → `src/app/`
   - `app.module.ts` → `src/app/` (replace existing)
   - `app.component.ts` → `src/app/` (replace existing)

4. Run the Angular app:
```bash
ng serve
```

The app will run on `http://localhost:4200`

## Usage Examples

### Create Table (POST)
```json
{
  "name": "Users",
  "columns": [
    { "name": "Id", "dataType": "Integer" },
    { "name": "Name", "dataType": "String" },
    { "name": "Age", "dataType": "Integer" },
    { "name": "IsActive", "dataType": "Boolean" }
  ]
}
```

### Insert Row (POST)
```json
{
  "values": {
    "Id": 1,
    "Name": "Alice",
    "Age": 25,
    "IsActive": true
  }
}
```

### Query Rows (POST)
```json
{
  "type": "Simple",
  "columnName": "Age",
  "operator": "GreaterThan",
  "value": 20
}
```

### Update Rows (PUT)
```json
{
  "condition": {
    "type": "Simple",
    "columnName": "Id",
    "operator": "Equal",
    "value": 1
  },
  "columnName": "Age",
  "newValue": 26
}
```

### Complex Query (AND condition)
```json
{
  "type": "And",
  "conditions": [
    {
      "type": "Simple",
      "columnName": "Age",
      "operator": "GreaterThan",
      "value": 20
    },
    {
      "type": "Simple",
      "columnName": "IsActive",
      "operator": "Equal",
      "value": true
    }
  ]
}
```

## Features

- ✅ RESTful API with all CRUD operations
- ✅ Query system with simple and complex conditions (AND/OR)
- ✅ Table cloning
- ✅ CORS enabled for Angular frontend
- ✅ Full Angular UI with all operations
- ✅ Real-time data updates
