import { Component, OnInit } from '@angular/core';
import { DatabaseService } from './database.service';
import { StateService } from './state.service';

@Component({
  selector: 'app-explorer-page',
  standalone: false,
  templateUrl: './explorer-page.component.html',
})
export class ExplorerPageComponent implements OnInit {
  selectedTable: any = null;
  message = '';
  newRow: any = {};
  queryCondition = { type: 'Simple', columnName: '', operator: 'Equal', value: '' as any };
  updateData = { condition: { type: 'Simple', columnName: '', operator: 'Equal', value: '' as any }, columnName: '', newValue: '' as any };
  queryType: 'Simple' | 'And' | 'Or' = 'Simple';
  conditions: any[] = [{ columnName: '', operator: 'Equal', value: '' as any }];

  constructor(private db: DatabaseService, private state: StateService) {}

  ngOnInit() {
    this.selectedTable = this.state.selectedTable;
    if (this.selectedTable) this.initNewRow();
  }

  private showMessage(msg: string) {
    this.message = msg;
    setTimeout(() => { if (this.message === msg) this.message = ''; }, 3000);
  }

  private initNewRow() {
    this.newRow = {};
    this.selectedTable?.schema?.forEach((c: any) => {
      this.newRow[c.name] = c.dataType === 'Integer' ? 0 : '';
    });
  }

  private refreshTable() {
    this.db.getTable(this.selectedTable.name).subscribe({
      next: (t) => { this.selectedTable = t; this.state.selectedTable = t; this.initNewRow(); },
      error: (e) => this.showMessage('Error: ' + e.message)
    });
  }

  insertRow() {
    const typedRow: any = {};
    this.selectedTable.schema.forEach((c: any) => {
      const v = this.newRow[c.name];
      typedRow[c.name] = c.dataType === 'Integer' ? (parseInt(v) || 0)
                       : c.dataType === 'Boolean' ? (v === true || v === 'true')
                       : (v || '');
    });
    this.db.insertRow(this.selectedTable.name, { values: typedRow }).subscribe({
      next: () => { this.showMessage('Row inserted!'); this.refreshTable(); },
      error: (e) => this.showMessage('Error: ' + (e.error?.message || e.message))
    });
  }

  addCondition() { this.conditions.push({ columnName: '', operator: 'Equal', value: '' }); }
  removeCondition(i: number) { if (this.conditions.length > 1) this.conditions.splice(i, 1); }

  private castValue(colName: string, value: any) {
    const col = this.selectedTable.schema.find((c: any) => c.name === colName);
    if (!col) return value;
    if (col.dataType === 'Integer') return parseInt(value) || 0;
    if (col.dataType === 'Boolean') return value === true || value === 'true';
    return value;
  }

  queryRows() {
    let query: any;
    if (this.queryType === 'Simple') {
      query = { type: 'Simple', columnName: this.queryCondition.columnName, operator: this.queryCondition.operator, value: this.castValue(this.queryCondition.columnName, this.queryCondition.value) };
    } else {
      query = { type: this.queryType, conditions: this.conditions.map(c => ({ type: 'Simple', columnName: c.columnName, operator: c.operator, value: this.castValue(c.columnName, c.value) })) };
    }
    this.db.queryRows(this.selectedTable.name, query).subscribe({
      next: (rows) => { this.selectedTable.rows = rows; this.showMessage(`${rows.length} rows returned`); },
      error: (e) => this.showMessage('Error: ' + (e.error || e.message))
    });
  }

  showAllRows() { this.refreshTable(); }

  updateRows() {
    const req = {
      condition: { type: 'Simple', columnName: this.updateData.condition.columnName, operator: this.updateData.condition.operator, value: this.castValue(this.updateData.condition.columnName, this.updateData.condition.value) },
      columnName: this.updateData.columnName,
      newValue: this.castValue(this.updateData.columnName, this.updateData.newValue)
    };
    this.db.updateRows(this.selectedTable.name, req).subscribe({
      next: () => { this.showMessage('Rows updated!'); this.refreshTable(); },
      error: (e) => this.showMessage('Error: ' + (e.error || e.message))
    });
  }

  deleteRows() {
    const query = { type: 'Simple', columnName: this.queryCondition.columnName, operator: this.queryCondition.operator, value: this.castValue(this.queryCondition.columnName, this.queryCondition.value) };
    this.db.deleteRows(this.selectedTable.name, query).subscribe({
      next: () => { this.showMessage('Rows deleted!'); this.refreshTable(); },
      error: (e) => this.showMessage('Error: ' + (e.error || e.message))
    });
  }

  cloneTable() {
    const clonedName = this.selectedTable.name + '_copy';
    this.db.cloneTable(this.selectedTable.name).subscribe({
      next: () => this.showMessage(`Cloned as '${clonedName}'!`),
      error: (e) => this.showMessage('Error: ' + (e.error || e.message))
    });
  }
}
