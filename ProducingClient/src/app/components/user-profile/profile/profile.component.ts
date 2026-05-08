import { NgFor } from '@angular/common';
import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { RouterModule } from '@angular/router';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { UserProfileService } from 'src/services/components/users/user-profile.service';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [NgFor, RouterModule],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.css'
})
export class ProfileComponent implements OnInit {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  user: GetUserDto = {
    userId: '',
    firstName: '',
    lastName: '',
    avatarUrl: '',
    email: '',
    roles: [],
    contactInfoId: 0,
    enableNotifications: false,
    title: '',
  };

  defaultAvatar: string = 'assets/avatar/user.png';

  constructor(private userProfileService: UserProfileService) { }

  ngOnInit(): void {
    this.loadUserProfile();
  }

  get avatarImageUrl(): string {
    return this.user.avatarUrl || this.defaultAvatar;
  }

  //NOTE: cka ka dasht me thon autori me 'current'
  loadUserProfile(): void {
    this.userProfileService.getUserProfile('current').subscribe((user) => {
      this.user = user;
    });
  }

  triggerFileInput(event: Event): void {
    event.stopPropagation();
    this.fileInput.nativeElement.click();
  }

  onAvatarUpload(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;

    console.log('Avatar uploaded', file);
  }
}