import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';

import { AppComponent } from './app.component';
import { TablesPageComponent } from './tables-page.component';
import { ExplorerPageComponent } from './explorer-page.component';
import { DatabaseComponent } from './database.component';

const routes: Routes = [
  { path: 'tables', component: TablesPageComponent },
  { path: 'explorer', component: ExplorerPageComponent },
  { path: '**', redirectTo: 'tables' }
];

@NgModule({
  declarations: [
    AppComponent,
    TablesPageComponent,
    ExplorerPageComponent,
    DatabaseComponent,
  ],
  imports: [
    BrowserModule,
    CommonModule,
    HttpClientModule,
    FormsModule,
    RouterModule.forRoot(routes),
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
