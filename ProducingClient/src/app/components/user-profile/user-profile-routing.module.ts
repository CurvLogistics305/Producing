import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ProfileComponent } from './profile/profile.component';

const routes: Routes = [
  {
    path: '',
    component: ProfileComponent, // Parent component
    children: [
      { path: 'summary', loadComponent: () => import('./profile/profile-summary/profile-summary.component').then(c => c.ProfileSummaryComponent) },
      { path: 'details', loadComponent: () => import('./profile/profile-details/profile-details.component').then(c => c.ProfileDetailsComponent) },
      { path: 'notes', loadComponent: () => import('./profile/user-notes/user-notes.component').then(c => c.UserNotesComponent) },
      { path: 'timeline', loadComponent: () => import('./profile/user-timeline/user-timeline.component').then(c => c.UserTimelineComponent) },
      { path: 'chats', loadComponent: () => import('./profile/user-chats/user-chats.component').then(c => c.UserChatsComponent) },
      { path: 'groups', loadComponent: () => import('./profile/user-groups/user-groups.component').then(c => c.UserGroupsComponent) },
      { path: 'documents', loadComponent: () => import('./profile/user-documents/user-documents.component').then(c => c.UserDocumentsComponent) },
      { path: 'files', loadComponent: () => import('./profile/user-files/user-files.component').then(c => c.UserFilesComponent) },
      { path: '', redirectTo: 'summary', pathMatch: 'full' }, // Default to Summary
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class UserProfileRoutingModule { }
