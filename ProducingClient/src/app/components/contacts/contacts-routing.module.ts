import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ContactDetailsComponent } from './contact-details/contact-details.component';
import { ContactLayoutComponent } from './contact-layout/contact-layout.component';
import { ContactsComponent } from './contacts.component';
import { CreateContactComponent } from './create-contact/create-contact.component';
import { ContactSummaryComponent } from './contact-summary/contact-summary.component';
import { ContactsListCardComponent } from './contacts-list-card/contacts-list-card.component';
import { ContactsListTableComponent } from './contacts-list-table/contacts-list-table.component';

const routes: Routes = [
  {
    path: 'contacts',
    component: ContactsComponent
  },
  { path: 'create', component: CreateContactComponent },
  {
    path: ':name/:contactId',
    component: ContactLayoutComponent,
    children: [
      { path: 'summary', component: ContactSummaryComponent },
      { path: 'details', component: ContactDetailsComponent },
      { path: 'list-table', component: ContactsListTableComponent },
      { path: 'list-card', component: ContactsListCardComponent },
      // { path: 'shipments', component: ContactShipmentsComponent },
      // { path: 'contacts', component: ContactContactsComponent },
      // { path: 'messenger', component: ContactMessengerComponent },
      // { path: 'documents', component: ContactDocumentsComponent },
      // { path: 'notes', component: ContactNotesComponent },
      // { path: 'timeline', component: ContactTimelineComponent },
      // { path: 'locations', component: ContactLocationsComponent },
      // { path: 'tasks', component: ContactTasksComponent },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ContactsRoutingModule { }
