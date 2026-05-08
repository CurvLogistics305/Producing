import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { UpdateUserDto } from 'src/DTOs/user/updateUserDto';
import { AppFile } from 'src/models/global/appFile';
import { UserService } from 'src/services/shared/user.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { User } from 'src/models/global/user';

@Injectable({
  providedIn: 'root'
})
export class UserProfileService {
  constructor(private userService: UserService,
    private fileService: FileService
  ) { }

  get currentUserValue(): User | null {
    return this.userService.currentUserValue; // Expose current user value from UserService
  }

  getUserProfile(userId: string): Observable<GetUserDto> {
    return this.userService.getUserById(userId);
  }

  updateUserProfile(userId: string, userProfile: UpdateUserDto): Observable<void> {
    return this.userService.updateUserProfile(userId, userProfile);
  }

  uploadAvatar(file: File, userId: string): Observable<AppFile> {
    return this.fileService.uploadFile(file, 'Avatar', userId);
  }
}

// getUserProfile(userId: string): Observable<GetUserDto> {
//   return this.apiService.getById<GetUserDto>(this.path, userId);
// }

// updateUserProfile(userId: string, userProfile: UpdateUserDto): Observable<void> {
//   return this.apiService.put<void, UpdateUserDto>(`${this.path}/${userId}`, userProfile);
// }