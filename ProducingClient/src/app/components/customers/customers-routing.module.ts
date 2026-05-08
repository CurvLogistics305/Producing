import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CustomerLayoutComponent } from './customer-layout/customer-layout.component';
import { CustomerSummaryComponent } from './customer-summary/customer-summary.component';
import { CustomerDetailsComponent } from './customer-details/customer-details.component';
import { CustomerShipmentsComponent } from './customer-shipments/customer-shipments.component';
import { CustomerContactsComponent } from './customer-contacts/customer-contacts.component';
import { CustomerMessengerComponent } from './customer-messenger/customer-messenger.component';
import { CustomerDocumentsComponent } from './customer-documents/customer-documents.component';
import { CustomerNotesComponent } from './customer-notes/customer-notes.component';
import { CustomerTimelineComponent } from './customer-timeline/customer-timeline.component';
import { CustomerLocationsComponent } from './customer-locations/customer-locations.component';
import { CustomerTasksComponent } from './customer-tasks/customer-tasks.component';
import { CustomersComponent } from './customers.component';
import { CreateCustomerComponent } from './create-customer/create-customer.component';
import { CustomerCreditApplicationDetailsComponent } from './customer-credit-application-details/customer-credit-application-details.component';
import { CustomerCreditApplicationsComponent } from './customer-credit-applications/customer-credit-applications.component';
import { CreditApplicationCreatorComponent } from './create-customer/credit-application-creator/credit-application-creator.component';
import { EditCustomerComponent } from './edit-customer/edit-customer.component';

const routes: Routes = [
  { path: '', component: CustomersComponent },
  {
    path: 'customers',
    component: CustomersComponent
  },

  {
    path: 'credit-applications',
    component: CustomerCreditApplicationsComponent
  },

  {
    path: 'credit-applications/create',
    component: CreditApplicationCreatorComponent,
    data: { context: 'standalone' }
  },

  // NEW: Single Credit Application view/edit
  {
    path: 'credit-applications/:id',
    component: CustomerCreditApplicationDetailsComponent
  },

  { path: 'create', component: CreateCustomerComponent },
  {
    path: 'edit/:customerId',
    component: EditCustomerComponent
  },

  {
    // path: ':name/:customerId',
    // component: CustomerLayoutComponent,
    path: 'view/:customerId',
    component: CustomerLayoutComponent,
    children: [
      { path: 'summary', component: CustomerSummaryComponent },
      { path: 'details', component: CustomerDetailsComponent },
      { path: 'shipments', component: CustomerShipmentsComponent },
      { path: 'contacts', component: CustomerContactsComponent },
      { path: 'messenger', component: CustomerMessengerComponent },
      { path: 'documents', component: CustomerDocumentsComponent },
      { path: 'notes', component: CustomerNotesComponent },
      // { path: 'timeline', component: CustomerTimelineComponent },
      { path: 'locations', component: CustomerLocationsComponent },
      { path: 'tasks', component: CustomerTasksComponent },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class CustomersRoutingModule { }
