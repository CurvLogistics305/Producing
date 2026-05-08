import { NgIf, NgFor, NgClass } from '@angular/common';
import { Component, HostListener, ElementRef, OnInit, ViewChild, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { UpdateUserDto } from 'src/DTOs/user/updateUserDto';
import { AuthService } from 'src/services/auth/auth.service';
import { UserProfileService } from 'src/services/components/users/user-profile.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-user-profile-inner',
  templateUrl: './user-profile-inner.component.html',
  styleUrls: ['./user-profile-inner.component.css'],
  standalone: true,
  imports: [NgIf, NgFor, NgClass, FormsModule],
})
export class UserProfileInnerComponent implements OnInit, OnDestroy {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>; // ViewChild for the file input
  @ViewChild('dropdownMenu') dropdownMenu!: ElementRef<HTMLUListElement>; // Reference to the dropdown menu

  user: GetUserDto = {
    userId: '',
    firstName: '',
    lastName: '',
    avatarUrl: '',
    email: '',
    roles: [],
    contactInfoId: 0,
    enableNotifications: false,
  };

  defaultAvatar: string = 'assets/avatar/user.png';
  isProfileUserDropdownVisible = false; // Dropdown visibility state
  private destroy$ = new Subject<void>(); // To manage subscriptions
  isRolesLoading = true; // Loading state for roles

  constructor(
    private userProfileService: UserProfileService,
    private fileService: FileService,
    private userService: UserService,
    private authService: AuthService,
    private elementRef: ElementRef,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadUserProfile(); // Encapsulate logic
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete(); // Clean up subscriptions
  }

  loadUserProfile(): void {
    this.userService.currentUser$
      .pipe(takeUntil(this.destroy$))
      .subscribe((currentUser) => {
        if (currentUser?.userId) {
          this.userProfileService.getUserProfile(currentUser.userId)
            .pipe(takeUntil(this.destroy$))
            .subscribe((userProfile) => {
              this.user = {
                ...userProfile,
                roles: currentUser.roles || userProfile.roles || [],
              };
              this.isRolesLoading = false; // Set roles loading to false after loading
              console.log('User Profile Loaded', this.user);
            });
        }
      });
  }

  get avatarImageUrl(): string {
    return this.user.avatarUrl || this.defaultAvatar;
  }

  onImageError(event: Event): void {
    const imgElement = event.target as HTMLImageElement;
    imgElement.src = this.defaultAvatar; // Fallback image
  }

  onSaveProfile(updatedUser: UpdateUserDto): void {
    this.userProfileService.updateUserProfile(this.user.userId, updatedUser)
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.loadUserProfile(); // Refresh the profile after saving
      });
  }

  onAvatarUpload(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];

    if (!file || !this.user.userId) {
      console.error('No file selected or user ID is missing');
      return;
    }

    this.fileService.getUserAvatarFile(this.user.userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
        (avatarFile) => {
          if (avatarFile) {
            this.fileService.deleteFile(avatarFile.fileId)
              .pipe(takeUntil(this.destroy$))
              .subscribe(
                () => this.uploadNewAvatar(file),
                (error) => console.error('Error deleting previous avatar', error)
              );
          } else {
            this.uploadNewAvatar(file);
          }
        },
        (error) => {
          console.error('Error fetching avatar', error);
          this.uploadNewAvatar(file); // Proceed to upload even if fetching fails
        }
      );
  }

  private uploadNewAvatar(file: File): void {
    this.fileService.uploadFile(file, 'Avatar', this.user.userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe((uploadedFile) => {
        const newAvatarUrl = this.fileService.constructFileUrl(uploadedFile.filePath);
        this.user.avatarUrl = newAvatarUrl;

        const updatedUser: UpdateUserDto = {
          ...this.user,
          avatarUrl: newAvatarUrl,
        };

        this.userProfileService.updateUserProfile(this.user.userId, updatedUser)
          .pipe(takeUntil(this.destroy$))
          .subscribe(() => {
            this.loadUserProfile(); // Reload user profile after avatar update
          });
      });
  }

  triggerFileInput(event: Event): void {
    event.stopPropagation(); // Prevent dropdown from closing
    this.fileInput.nativeElement.click();
  }

  toggleProfileUserDropdown(event: Event): void {
    event.stopPropagation(); // Prevent triggering the document click listener
    this.isProfileUserDropdownVisible = !this.isProfileUserDropdownVisible;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const target = event.target as HTMLElement;
    if (!this.elementRef.nativeElement.contains(target)) {
      this.isProfileUserDropdownVisible = false;
    }
  }

  // Redirect to the user profile page
  redirectToUserProfile(): void {
    console.log('Redirecting to user profile...');
    this.router.navigate(['/user-profile/summary']);
  }

  // Toggle notifications
  toggleNotifications(): void {
    this.user.enableNotifications = !this.user.enableNotifications;
    console.log('Notifications changed');
  }

  // Check for admin role
  hasAdminRole(): boolean {
    //return this.user.roles?.some((role) => role.toLowerCase() === 'admin');
    return this.authService.hasRole('admin');
  }

  // Navigate to admin console
  navigateToAdminConsole(): void {
    console.log('Navigating to Admin Console');
  }

  // Logout
  logout(): void {
    console.log('Logging out');
    this.authService.logout();
  }
}
