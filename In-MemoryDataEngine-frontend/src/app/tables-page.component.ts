import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { DatabaseService } from './database.service';
import { StateService } from './state.service';

@Component({
  selector: 'app-tables-page',
  standalone: false,
  templateUrl: './tables-page.component.html',
})
export class TablesPageComponent implements OnInit {
  tables: string[] = [];
  message = '';
  newTable = { name: '', columns: [{ name: '', dataType: 'String' }] };

  constructor(
    private db: DatabaseService,
    private state: StateService,
    private router: Router
  ) {}

  ngOnInit() { this.loadTables(); }

  private showMessage(msg: string) {
    this.message = msg;
    setTimeout(() => { if (this.message === msg) this.message = ''; }, 3000);
  }

  loadTables() {
    this.db.getTables().subscribe({
      next: (t) => { this.tables = t; },
      error: (e) => this.showMessage('Error: ' + e.message)
    });
  }

  selectTable(name: string) {
    this.db.getTable(name).subscribe({
      next: (table) => {
        this.state.selectedTable = table;
        this.router.navigate(['/explorer']);
      },
      error: (e) => this.showMessage('Error: ' + e.message)
    });
  }

  deleteTable(name: string) {
    if (!confirm(`Delete table "${name}"?`)) return;
    this.db.deleteTable(name).subscribe({
      next: () => {
        this.showMessage('Table deleted!');
        if (this.state.selectedTable?.name === name) this.state.selectedTable = null;
        this.loadTables();
      },
      error: (e) => this.showMessage('Error: ' + e.message)
    });
  }

  addColumn() { this.newTable.columns.push({ name: '', dataType: 'String' }); }
  removeColumn(i: number) { this.newTable.columns.splice(i, 1); }

  createTable() {
    this.db.createTable(this.newTable).subscribe({
      next: () => {
        this.showMessage('Table created!');
        this.newTable = { name: '', columns: [{ name: '', dataType: 'String' }] };
        this.loadTables();
      },
      error: (e) => this.showMessage('Error: ' + e.message)
    });
  }
}
