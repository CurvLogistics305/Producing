import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { forkJoin } from 'rxjs';
import { AccountingService } from '../../services/accounting.service';
import { GetAccountingNotificationRecipientDto } from 'src/DTOs/accounting/notificationRecipients/getAccountingNotificationRecipientDto';
import { GetUserDto } from 'src/DTOs/user/getUserDto';

@Component({
  selector: 'app-accounting-settings',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatIconModule,
    MatButtonModule,
    MatTooltipModule
  ],
  templateUrl: './accounting-settings.component.html',
  styleUrl: './accounting-settings.component.css'
})
export class AccountingSettingsComponent implements OnInit {

  recipients: GetAccountingNotificationRecipientDto[] = [];
  eligibleUsers: GetUserDto[] = [];

  newExternalEmail = '';
  saving = false;
  loading = true;
  errorMessage = '';
  successMessage = '';

  constructor(private accountingService: AccountingService) {}

  ngOnInit(): void {
    this.load();
  }

  private load(): void {
    this.loading = true;
    forkJoin({
      recipients: this.accountingService.getNotificationRecipients(),
      users: this.accountingService.getAccountingEligibleUsers()
    }).subscribe({
      next: ({ recipients, users }) => {
        this.recipients = recipients;
        this.eligibleUsers = users;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.errorMessage = 'Failed to load settings.';
      }
    });
  }

  get appUserRecipients(): GetAccountingNotificationRecipientDto[] {
    return this.recipients.filter(r => r.userId !== null);
  }

  get externalRecipients(): GetAccountingNotificationRecipientDto[] {
    return this.recipients.filter(r => r.userId === null);
  }

  isUserSubscribed(user: GetUserDto): boolean {
    return this.recipients.some(r => r.userId === user.userId);
  }

  getRecipientForUser(user: GetUserDto): GetAccountingNotificationRecipientDto | undefined {
    return this.recipients.find(r => r.userId === user.userId);
  }

  addUser(user: GetUserDto): void {
    if (this.isUserSubscribed(user)) return;
    this.saving = true;
    this.clearMessages();

    this.accountingService.addNotificationRecipient({
      email: user.email ?? '',
      displayName: `${user.firstName} ${user.lastName}`.trim(),
      userId: user.userId
    }).subscribe({
      next: () => {
        this.successMessage = `${user.firstName} ${user.lastName} added.`;
        this.load();
        this.saving = false;
      },
      error: () => {
        this.errorMessage = 'Failed to add user.';
        this.saving = false;
      }
    });
  }

  removeRecipient(recipientId: number): void {
    this.saving = true;
    this.clearMessages();

    this.accountingService.removeNotificationRecipient(recipientId).subscribe({
      next: () => {
        this.recipients = this.recipients.filter(r => r.recipientId !== recipientId);
        this.saving = false;
      },
      error: () => {
        this.errorMessage = 'Failed to remove recipient.';
        this.saving = false;
      }
    });
  }

  addExternalEmail(): void {
    const email = this.newExternalEmail.trim().toLowerCase();
    if (!email || !this.isValidEmail(email)) {
      this.errorMessage = 'Please enter a valid email address.';
      return;
    }

    if (this.recipients.some(r => r.email === email)) {
      this.errorMessage = 'This email is already in the list.';
      return;
    }

    this.saving = true;
    this.clearMessages();

    this.accountingService.addNotificationRecipient({ email }).subscribe({
      next: () => {
        this.newExternalEmail = '';
        this.successMessage = `${email} added.`;
        this.load();
        this.saving = false;
      },
      error: () => {
        this.errorMessage = 'Failed to add email.';
        this.saving = false;
      }
    });
  }

  private isValidEmail(email: string): boolean {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
  }

  private clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }

  getUserRoleLabel(user: GetUserDto): string {
    const roles = user.roles ?? [];
    if (roles.includes('Admin')) return 'Admin';
    if (roles.includes('Accountant')) return 'Accountant';
    return '';
  }
}
