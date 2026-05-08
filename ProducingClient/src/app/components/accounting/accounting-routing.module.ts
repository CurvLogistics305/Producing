import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AccountingComponent } from './accounting.component';
import { AccountingApOrdersComponent } from './pages/accounting-ap-orders/accounting-ap-orders.component';
import { PayablesComponent } from './pages/payables/payables.component';
import { SalesPeopleComponent } from './pages/sales-people/sales-people.component';
import { SalesPeopleDetailComponent } from './pages/sales-people/sales-people-detail/sales-people-detail.component';
import { ArAgingComponent } from './pages/ar-aging/ar-aging.component';
import { FinancialReportsComponent } from './pages/financial-reports/financial-reports.component';
import { CommissionsComponent } from './pages/commissions/commissions.component';
import { ReceivablesComponent } from './pages/receivables/receivables.component';
import { ApAgingComponent } from './pages/ap-aging/ap-aging.component';
import { AccountingSettingsComponent } from './pages/accounting-settings/accounting-settings.component';

const routes: Routes = [
  {
    path: '',
    component: AccountingComponent
  },
  { path: 'payables', component: PayablesComponent },
  { path: 'ap-orders', component: AccountingApOrdersComponent },
  { path: 'receivables', component: ReceivablesComponent },
  { path: 'sales-people', component: SalesPeopleComponent },
  { path: 'sales-people/:id', component: SalesPeopleDetailComponent },
  { path: 'ar-aging', component: ArAgingComponent },
  { path: 'detailed-aging', redirectTo: 'ar-aging', pathMatch: 'full' },
  { path: 'financial-reports', component: FinancialReportsComponent },
  { path: 'commissions', component: CommissionsComponent },
  { path: 'ap-aging', component: ApAgingComponent },
  { path: 'settings', component: AccountingSettingsComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AccountingRoutingModule { }