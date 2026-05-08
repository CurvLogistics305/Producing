import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { filter, Subscription } from 'rxjs';
import { User } from 'src/models/global/user';
import { AuthService } from 'src/services/auth/auth.service';
import { UserService } from 'src/services/shared/user.service';
import { SearchComponent } from './search/search.component';
import { ChatContainerComponent } from './chat/chat-container/chat-container.component';
import { UserProfileInnerComponent } from './user-profile-inner/user-profile-inner.component';
import { NotificationsComponent } from '../shared/notifications/notifications.component';
import { QuickCreateNavComponent } from '../shared/quick-create-nav/quick-create-nav.component';

@Component({
  standalone: true,
  imports: [
    SearchComponent,
    QuickCreateNavComponent,
    ChatContainerComponent,
    UserProfileInnerComponent,
    NotificationsComponent,
    RouterModule,
  ],
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrl: './header.component.css',
})
export class HeaderComponent implements OnInit, OnDestroy {
  currentUser: User | null = null;
  private subscriptions: Subscription = new Subscription();

  constructor(
    private userService: UserService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit() {
    this.subscriptions.add(
      this.userService.currentUser$
        .pipe(filter((user) => !!user)) // Ensure non-null user
        .subscribe((user) => {
          this.currentUser = user;
          console.log('Header Loaded: Current User:', this.currentUser);
        })
    );
  }

  // ngOnInit() {
  //   this.subscriptions.add(
  //     this.userService.currentUser$
  //       .pipe(filter((user) => user !== null)) // Filter out initial null values
  //       .subscribe((user) => {
  //         if (user) {
  //           this.currentUser = user;
  //           console.log('currentUser', this.currentUser);
  //         } else {
  //           console.error('No current user found');
  //         }
  //       })
  //   );
  // }
  // bell icon for future onclick events
  // Handle bell icon clicked
  onNotificationBellClick() {
    console.log('Bell icon clicked');
    // Example: show toast, or reset badge count if needed
  }

  // Handle notification dismissal
  onNotificationRemoved(notificationId: number) {
    console.log(`Notification ID ${notificationId} dismissed`);
    // Example: sync with server or show a snackbar
  }
  ngOnDestroy() {
    this.subscriptions.unsubscribe();
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
