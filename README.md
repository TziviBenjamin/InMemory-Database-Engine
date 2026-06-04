# In-Memory Data Engine — Full-Stack Application

## Architecture & Design Patterns
The engine leverages 8 core software design patterns:

* **Singleton**: Manages the global Database state.
* **Builder**: Fluent, chainable API for table definition.
* **Prototype**: Table cloning without side-effects.
* **Facade**: Unified `DBClient` interface.
* **Composite**: Nested logical condition trees (AND/OR).
* **Command**: Discrete transactional operation blocks.
* **Observer**: Extensible logging and event system.
* **Iterator**: Flexible row traversal strategies.

## Backend API Endpoints
Running on `http://localhost:5000`:

* `GET /api/database/tables` : Get all tables.
* `POST /api/database/tables` : Create a new table.
* `POST /api/database/tables/{tableName}/rows` : Insert a row.
* `POST /api/database/tables/{tableName}/query` : Query with conditions.

## Frontend Dashboard (Angular)
Running on `http://localhost:4200`:

```bash
npm install -g @angular/cli
cd In-MemoryDataEngine-frontend
npm install
ng serve
