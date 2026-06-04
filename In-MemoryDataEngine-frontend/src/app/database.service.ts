import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DatabaseService {
  private apiUrl = '/api/database';

  constructor(private http: HttpClient) { }

  getTables(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/tables`);
  }

  getTable(tableName: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/tables/${tableName}`);
  }

  createTable(table: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/tables`, table, { responseType: 'text' });
  }

  deleteTable(tableName: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/tables/${tableName}`, { responseType: 'text' });
  }

  insertRow(tableName: string, row: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/tables/${tableName}/rows`, row, { responseType: 'text' });
  }

  queryRows(tableName: string, condition: any): Observable<any[]> {
    return this.http.post<any[]>(`${this.apiUrl}/tables/${tableName}/query`, condition);
  }

  updateRows(tableName: string, updateData: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/tables/${tableName}/rows`, updateData, { responseType: 'text' });
  }

  deleteRows(tableName: string, condition: any): Observable<any> {
    return this.http.delete(`${this.apiUrl}/tables/${tableName}/rows`, { 
      body: condition, 
      responseType: 'text' 
    });
  }

  cloneTable(tableName: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/tables/${tableName}/clone`, {}, { responseType: 'text' });
  }

  getLogs(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/logs`);
  }
}