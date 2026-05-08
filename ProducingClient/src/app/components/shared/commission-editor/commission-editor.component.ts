import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { UpdateUserDto } from 'src/DTOs/user/updateUserDto';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-commission-editor',
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './commission-editor.component.html',
  styleUrl: './commission-editor.component.css',
  standalone: true
})
export class CommissionEditorComponent {
  @Input() user!: GetUserDto;

  isEditing = false;
  isSaving = false;

  // UI value (percentage)
  commissionInput: number | null = null;

  constructor(private userService: UserService,
    private toastr: ToastrService
  ) { }

  ngOnInit() {
    this.setInitialValue();
  }

  ngOnChanges() {
    this.setInitialValue();
  }

  get displayCommission(): string {
    if (!this.user?.commissionRate) return 'Not set';
    return (this.user.commissionRate * 100).toFixed(0) + '%';
  }

  private setInitialValue() {
    this.commissionInput =
      this.user?.commissionRate != null
        ? this.user.commissionRate * 100
        : null;
  }

  get canEdit(): boolean {
    return this.userService.hasRole('Accountant') || this.userService.hasRole('Admin');
  }

  startEdit() {
    if (!this.canEdit) return;
    this.isEditing = true;
  }

  cancelEdit() {
    this.isEditing = false;
    this.setInitialValue();
  }

  save() {
    if (!this.user || this.commissionInput == null) return;

    if (this.commissionInput < 0 || this.commissionInput > 100) {
      this.toastr.warning('Commission must be between 0 and 100', 'Invalid value');
      return;
    }

    this.isSaving = true;

    const payload: UpdateUserDto = {
      firstName: this.user.firstName,
      lastName: this.user.lastName,
      email: this.user.email,
      title: this.user.title,
      avatarUrl: this.user.avatarUrl,
      isActive: this.user.isActive,
      commissionRate: this.commissionInput / 100,

      contactInfoId:
        this.user.contactInfoId && this.user.contactInfoId !== 0
          ? this.user.contactInfoId
          : undefined,

      enableNotifications:
        this.user.enableNotifications ?? undefined
    };

    this.userService.updateUserProfile(this.user.userId, payload).subscribe({
      next: () => {
        this.user.commissionRate = payload.commissionRate;

        this.toastr.success(
          'Commission updated successfully',
          'Success'
        );

        this.isEditing = false;
        this.isSaving = false;
      },
      error: (err) => {
        console.error(err);

        this.toastr.error(
          'Failed to update commission',
          'Error'
        );

        this.isSaving = false;
      }
    });
  }
}
