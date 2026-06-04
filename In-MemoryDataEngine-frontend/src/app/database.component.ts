import { Component, OnInit } from '@angular/core';
import { DatabaseService } from './database.service';

@Component({
  selector: 'app-database',
  standalone: false,
  templateUrl: './database.component.html',
  styleUrls: ['./database.component.css']
})
export class DatabaseComponent implements OnInit {
  tables: string[] = [];
  selectedTable: any = null;
  message: string = '';
  logs: string[] = [];
  activePage: 'tables' | 'explorer' = 'tables';

  // Form data
  newTable = { name: '', columns: [{ name: '', dataType: 'String' }] };
  newRow: any = {};
  queryCondition = { type: 'Simple', columnName: '', operator: 'Equal', value: '' as any };
  updateData = { condition: { type: 'Simple', columnName: '', operator: 'Equal', value: '' as any }, columnName: '', newValue: '' as any };
  
  // Complex query
  queryType: 'Simple' | 'And' | 'Or' = 'Simple';
  conditions: any[] = [{ columnName: '', operator: 'Equal', value: '' as any }];

  constructor(private databaseService: DatabaseService) { }

  ngOnInit(): void {
    this.loadTables();
  }

  loadLogs(): void {
    this.databaseService.getLogs().subscribe({
      next: (data) => {
        console.log('Logs received:', data);
        this.logs = data;
      },
      error: (err) => console.error('Error loading logs:', err)
    });
  }

  private showMessage(msg: string): void {
    this.message = msg;
    setTimeout(() => { if (this.message === msg) this.message = ''; }, 3000);
  }

  loadTables(): void {
    this.databaseService.getTables().subscribe({
      next: (tables) => {
        this.tables = tables;
        this.showMessage(`Loaded ${tables.length} tables`);
      },
      error: (error) => this.showMessage('Error loading tables: ' + error.message)
    });
  }

  selectTable(tableName: string): void {
    this.databaseService.getTable(tableName).subscribe({
      next: (table) => {
        this.selectedTable = table;
        this.initializeNewRow();
        this.showMessage(`Selected table: ${tableName}`);
      },
      error: (error) => this.showMessage('Error loading table: ' + error.message)
    });
  }

  initializeNewRow(): void {
    this.newRow = {};
    if (this.selectedTable?.schema) {
      this.selectedTable.schema.forEach((column: any) => {
        this.newRow[column.name] = column.dataType === 'Integer' ? 0 : '';
      });
    }
  }

  addColumn(): void {
    this.newTable.columns.push({ name: '', dataType: 'String' });
  }

  removeColumn(index: number): void {
    this.newTable.columns.splice(index, 1);
  }

  createTable(): void {
    this.databaseService.createTable(this.newTable).subscribe({
      next: (response) => {
        this.showMessage('Table created successfully!');
        this.loadTables();
        this.loadLogs();
        this.newTable = { name: '', columns: [{ name: '', dataType: 'String' }] };
      },
      error: (error) => this.showMessage('Error creating table: ' + error.message)
    });
  }

  deleteTable(tableName: string): void {
    if (confirm(`Are you sure you want to delete table "${tableName}"?`)) {
      this.databaseService.deleteTable(tableName).subscribe({
        next: (response) => {
          this.showMessage('Table deleted successfully!');
          this.loadTables();
          this.loadLogs();
          if (this.selectedTable?.name === tableName) {
            this.selectedTable = null;
          }
        },
        error: (error) => this.showMessage('Error deleting table: ' + error.message)
      });
    }
  }

  insertRow(): void {
    if (!this.selectedTable) return;
    
    // Convert values to correct types based on schema
    const typedRow: any = {};
    this.selectedTable.schema.forEach((column: any) => {
      const value = this.newRow[column.name];
      if (column.dataType === 'Integer') {
        typedRow[column.name] = parseInt(value) || 0;
      } else if (column.dataType === 'Boolean') {
        typedRow[column.name] = value === true || value === 'true';
      } else {
        typedRow[column.name] = value || '';
      }
    });
    
    const payload = { values: typedRow };
    console.log('Sending payload:', JSON.stringify(payload));
    
    this.databaseService.insertRow(this.selectedTable.name, payload).subscribe({
      next: (response) => {
        this.showMessage('Row inserted successfully!');
        this.selectTable(this.selectedTable.name);
        this.loadLogs();
        this.initializeNewRow();
      },
      error: (error) => {
        console.error('Insert error:', error);
        console.error('Error details:', error.error);
        this.showMessage('Error inserting row: ' + (error.error?.message || error.error || error.message));
      }
    });
  }

  addCondition(): void {
    this.conditions.push({ columnName: '', operator: 'Equal', value: '' as any });
  }

  removeCondition(index: number): void {
    if (this.conditions.length > 1) {
      this.conditions.splice(index, 1);
    }
  }

  queryRows(): void {
    if (!this.selectedTable) return;

    let query: any;

    if (this.queryType === 'Simple') {
      const column = this.selectedTable.schema.find((c: any) => c.name === this.queryCondition.columnName);
      let queryValue = this.queryCondition.value;
      
      if (column) {
        if (column.dataType === 'Integer') {
          queryValue = parseInt(queryValue) || 0;
        } else if (column.dataType === 'Boolean') {
          queryValue = queryValue === true || queryValue === 'true';
        }
      }

      query = {
        type: 'Simple',
        columnName: this.queryCondition.columnName,
        operator: this.queryCondition.operator,
        value: queryValue
      };
    } else {
      // Complex query (AND/OR)
      const convertedConditions = this.conditions.map(cond => {
        const column = this.selectedTable.schema.find((c: any) => c.name === cond.columnName);
        let value = cond.value;
        
        if (column) {
          if (column.dataType === 'Integer') {
            value = parseInt(value) || 0;
          } else if (column.dataType === 'Boolean') {
            value = value === true || value === 'true';
          }
        }

        return {
          type: 'Simple',
          columnName: cond.columnName,
          operator: cond.operator,
          value: value
        };
      });

      query = {
        type: this.queryType,
        conditions: convertedConditions
      };
    }

    this.databaseService.queryRows(this.selectedTable.name, query).subscribe({
      next: (results) => {
        this.selectedTable.rows = results;
        this.showMessage(`Query returned ${results.length} rows`);
        this.loadLogs();
      },
      error: (error) => {
        console.error('Query error:', error);
        this.showMessage('Error querying rows: ' + (error.error || error.message));
      }
    });
  }

  updateRows(): void {
    if (!this.selectedTable) return;

    // Convert condition value to correct type
    const condColumn = this.selectedTable.schema.find((c: any) => c.name === this.updateData.condition.columnName);
    let condValue = this.updateData.condition.value;
    if (condColumn) {
      if (condColumn.dataType === 'Integer') {
        condValue = parseInt(condValue) || 0;
      } else if (condColumn.dataType === 'Boolean') {
        condValue = condValue === true || condValue === 'true';
      }
    }

    // Convert new value to correct type
    const updateColumn = this.selectedTable.schema.find((c: any) => c.name === this.updateData.columnName);
    let newValue = this.updateData.newValue;
    if (updateColumn) {
      if (updateColumn.dataType === 'Integer') {
        newValue = parseInt(newValue) || 0;
      } else if (updateColumn.dataType === 'Boolean') {
        newValue = newValue === true || newValue === 'true';
      }
    }

    const updateRequest = {
      condition: {
        type: this.updateData.condition.type,
        columnName: this.updateData.condition.columnName,
        operator: this.updateData.condition.operator,
        value: condValue
      },
      columnName: this.updateData.columnName,
      newValue: newValue
    };

    this.databaseService.updateRows(this.selectedTable.name, updateRequest).subscribe({
      next: (response) => {
        this.showMessage('Rows updated successfully!');
        this.selectTable(this.selectedTable.name);
        this.loadLogs();
      },
      error: (error) => {
        console.error('Update error:', error);
        this.showMessage('Error updating rows: ' + (error.error || error.message));
      }
    });
  }

  deleteRows(): void {
    if (!this.selectedTable) return;

    // Convert value to correct type based on column
    const column = this.selectedTable.schema.find((c: any) => c.name === this.queryCondition.columnName);
    let queryValue = this.queryCondition.value;
    
    if (column) {
      if (column.dataType === 'Integer') {
        queryValue = parseInt(queryValue) || 0;
      } else if (column.dataType === 'Boolean') {
        queryValue = queryValue === true || queryValue === 'true';
      }
    }

    const query = {
      type: this.queryCondition.type,
      columnName: this.queryCondition.columnName,
      operator: this.queryCondition.operator,
      value: queryValue
    };

    console.log('Deleting with query:', JSON.stringify(query));

    this.databaseService.deleteRows(this.selectedTable.name, query).subscribe({
      next: (response) => {
        console.log('Delete response:', response);
        this.showMessage('Rows deleted successfully!');
        this.selectTable(this.selectedTable.name);
        this.loadLogs();
      },
      error: (error) => {
        console.error('Delete error:', error);
        this.showMessage('Error deleting rows: ' + (error.error || error.message));
      }
    });
  }

  cloneTable(): void {
    if (!this.selectedTable) return;
    
    const clonedName = this.selectedTable.name + '_copy';
    this.databaseService.cloneTable(this.selectedTable.name).subscribe({
      next: (response) => {
        this.showMessage(`Table cloned as '${clonedName}' successfully!`);
        this.loadTables();
        this.loadLogs();
        setTimeout(() => { this.selectTable(clonedName); }, 500);
      },
      error: (error) => {
        console.error('Clone error:', error);
        this.showMessage('Error cloning table: ' + (error.error || error.message));
      }
    });
  }

  showAllRows(): void {
    if (!this.selectedTable) return;
    this.selectTable(this.selectedTable.name);
  }
}