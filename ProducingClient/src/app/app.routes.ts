import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { ForgotPasswordComponent } from './components/login/forgot-password/forgot-password.component';
import { ResetPasswordComponent } from './components/login/reset-password/reset-password.component';
import { LayoutComponent } from './components/layout/layout.component';
import { ContentAreaComponent } from './components/content-area/content-area.component';
import { ShippersComponent } from './components/customers/shippers/shippers.component';
import { GrowersComponent } from './components/customers/growers/growers.component';
import { CarriersComponent } from './components/carriers/carriers.component';
import { ContactsComponent } from './components/contacts/contacts.component';
import { VehiclesOverviewComponent } from './components/home/vehicles/vehicles-overview/vehicles-overview.component';
import { QuickbooksComponent } from './components/sidebar/quickbooks/quickbooks/quickbooks.component';
import { QuickbooksCallbackComponent } from './components/sidebar/quickbooks/quickbooks-callback/quickbooks-callback.component';
import { ShipmentsComponent } from './components/shipments/shipments.component';
import { ShipmentDetailsPageComponent } from './components/shipments/shipment-details-page/shipment-details-page.component';
import { ReportsComponent } from './components/reports/reports.component';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'forgot-password', component: ForgotPasswordComponent },
  { path: 'reset-password', component: ResetPasswordComponent },
  {
    path: '',
    component: LayoutComponent,
    // canActivate: [AuthGuard],
    children: [
      { path: 'home', component: ContentAreaComponent },
      { path: 'shippers', component: ShippersComponent },
      { path: 'growers', component: GrowersComponent },
      { path: 'carriers', component: CarriersComponent },
      { path: 'contacts', component: ContactsComponent },
      { path: 'vehicles-overview', component: VehiclesOverviewComponent },
      { path: 'quickbooks', component: QuickbooksComponent },
      { path: 'quickbooks-callback', component: QuickbooksCallbackComponent },
      { path: 'shipments', component: ShipmentsComponent },
      { path: 'shipment/:shipmentId', component: ShipmentDetailsPageComponent },
      { path: 'reports', component: ReportsComponent },
      {
        path: 'documents',
        loadChildren: () =>
          import('./components/documents/documents.module').then(
            (m) => m.DocumentsModule
          ),
      },
      {
        path: 'orders',
        loadChildren: () =>
          import('./components/orders/orders.module').then(
            (m) => m.OrdersModule
          ),
      },
      {
        path: 'products',
        loadChildren: () =>
          import('./components/products/products.module').then(
            (m) => m.ProductsModule
          ),
      },
      {
        path: 'customers',
        loadChildren: () =>
          import('./components/customers/customers.module').then(
            (m) => m.CustomersModule
          ),
      },
      {
        path: 'carriers',
        loadChildren: () =>
          import('./components/carriers/carriers.module').then(
            (m) => m.CarriersModule
          ),
      },
      {
        path: 'contacts',
        loadChildren: () =>
          import('./components/contacts/contacts.module').then(
            (m) => m.ContactsModule
          ),
      },
      {
        path: 'user-profile',
        loadChildren: () =>
          import('./components/user-profile/user-profile.module').then(
            (m) => m.UserProfileModule
          ),
      },
      {
        path: 'reports',
        loadChildren: () =>
          import('./components/reports/reports.module').then(
            (m) => m.ReportsModule
          ),
      },
      {
        path: 'accounting',
        loadChildren: () =>
          import('./components/accounting/accounting.module').then(
            (m) => m.AccountingModule
          ),
      },
    ],
  },
  { path: '**', redirectTo: 'login' },
];
