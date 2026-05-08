import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ReportCreateComponent } from './report-create/report-create.component';
import { ReportViewComponent } from './report-view/report-view.component';
import { ReportsComponent } from './reports.component';
import { ReportBuilderComponent } from './report-builder/report-builder.component';

const routes: Routes = [
  {
    path: '',
    component: ReportsComponent,
  },
  {
    path: 'create',
    component: ReportCreateComponent,
  },
  {
    path: 'view/:id',
    component: ReportViewComponent,
  },
  {
    path: 'builder/:reportId',
    component: ReportBuilderComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class ReportsRoutingModule { }
