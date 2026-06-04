import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class StateService {
  selectedTable$ = new BehaviorSubject<any>(null);

  get selectedTable() { return this.selectedTable$.value; }
  set selectedTable(t: any) { this.selectedTable$.next(t); }
}
