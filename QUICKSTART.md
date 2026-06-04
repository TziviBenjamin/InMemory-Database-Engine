# Quick Start Guide

## Step 1: Run the Backend API

Open a terminal and run:

```bash
cd "c:\Users\Tzivi Benjamin\OneDrive\Desktop\New folder\In-MemoryDataEngine\In-MemoryDataEngine"
dotnet run
```

The API will start on: **http://localhost:5000**

You should see: "Now listening on: http://localhost:5000"

## Step 2: Setup Angular Frontend

Open a NEW terminal and run:

```bash
cd "c:\Users\Tzivi Benjamin\OneDrive\Desktop\New folder\angular-client"
ng new database-client --routing=false --style=css
```

When prompted:
- Would you like to add Angular routing? → **No**
- Which stylesheet format? → **CSS**

## Step 3: Copy Angular Files

After the project is created, copy these files to the Angular project:

```bash
cd database-client
copy "..\database.service.ts" "src\app\"
copy "..\database.component.ts" "src\app\"
copy "..\database.component.html" "src\app\"
copy "..\database.component.css" "src\app\"
copy "..\app.module.ts" "src\app\"
copy "..\app.component.ts" "src\app\"
```

## Step 4: Run Angular

```bash
ng serve
```

The app will start on: **http://localhost:4200**

## Step 5: Open in Browser

Open your browser and go to: **http://localhost:4200**

---

## Test the API Directly (Optional)

You can test the API without Angular using these commands:

### Create a table:
```bash
curl -X POST http://localhost:5000/api/database/tables -H "Content-Type: application/json" -d "{\"name\":\"Users\",\"columns\":[{\"name\":\"Id\",\"dataType\":\"Integer\"},{\"name\":\"Name\",\"dataType\":\"String\"},{\"name\":\"Age\",\"dataType\":\"Integer\"}]}"
```

### Get all tables:
```bash
curl http://localhost:5000/api/database/tables
```

### Insert a row:
```bash
curl -X POST http://localhost:5000/api/database/tables/Users/rows -H "Content-Type: application/json" -d "{\"values\":{\"Id\":1,\"Name\":\"Alice\",\"Age\":25}}"
```

### Query rows:
```bash
curl -X POST http://localhost:5000/api/database/tables/Users/query -H "Content-Type: application/json" -d "{\"type\":\"Simple\",\"columnName\":\"Age\",\"operator\":\"GreaterThan\",\"value\":20}"
```

---

## Troubleshooting

**If port 5000 is in use:**
- Edit `Properties/launchSettings.json` and change the port number

**If Angular CLI is not installed:**
```bash
npm install -g @angular/cli
```

**If you get CORS errors:**
- Make sure the backend is running on port 5000
- Check that CORS is configured in Program.cs (already done)
