import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UserProfileRoutingModule } from './user-profile-routing.module';
import { ProfileSummaryComponent } from './profile/profile-summary/profile-summary.component';
import { ProfileDetailsComponent } from './profile/profile-details/profile-details.component';
import { ProfileComponent } from './profile/profile.component';
import { ToastrModule } from 'ngx-toastr';

@NgModule({
  declarations: [

  ],
  imports: [
    CommonModule,
    UserProfileRoutingModule,
    ToastrModule,

    ProfileComponent,
    ProfileSummaryComponent,
    ProfileDetailsComponent
  ]
})
export class UserProfileModule { }
