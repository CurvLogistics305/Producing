import { NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateAccountDetailDto } from 'src/DTOs/accounts/accountDetail/createAccountDetailDto';
import { CreateAccountDto } from 'src/DTOs/accounts/createAccountDto';
import { CreateOrSelectAccountDto } from 'src/DTOs/accounts/createOrSelectAccountDto';
import { GetAccountDto } from 'src/DTOs/accounts/getAccountDto';
import { AccountService } from 'src/services/components/accounts/account.service';

@Component({
  selector: 'app-account-selector',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './account-selector.component.html',
  styleUrl: './account-selector.component.css'
})
export class AccountSelectorComponent implements OnInit {
  accounts: GetAccountDto[] = [];
  selectedAccountId: number | null = null;
  selectedAccount: GetAccountDto | null = null;

  isCreatingAccount = false;
  isAddingAccountDetail = false; // Toggle for optional account detail

  newAccount: CreateAccountDto = {
    name: '',
    type: '',
    accountDetailId: 0
  };

  newAccountDetail: CreateAccountDetailDto = {
    type: '',
    name: '',
    mcNumber: '',
    dotNumber: '',
    isShareable: false
  };

  @Output() accountSelected = new EventEmitter<CreateOrSelectAccountDto>();

  constructor(private accountService: AccountService) { }

  ngOnInit(): void {
    this.loadAccounts();
  }

  loadAccounts() {
    this.accountService.getAllAccounts().subscribe({
      next: (accounts) => (this.accounts = accounts),
      error: (err) => console.error('Error fetching accounts:', err),
    });
  }

  onAccountChange() {
    this.isCreatingAccount = false;

    if (this.selectedAccountId == null) {
      console.warn("No account selected.");
      return;
    }

    this.selectedAccount = this.accounts.find(a => a.accountId === this.selectedAccountId) || null;

    console.log("🔄 Account changed:", this.selectedAccount); // should now log an actual object

    if (this.selectedAccount) {
      this.accountSelected.emit({ accountId: this.selectedAccount.accountId });
    }
  }

  toggleCreateAccount() {
    this.isCreatingAccount = !this.isCreatingAccount;
    if (this.isCreatingAccount) {
      this.selectedAccountId = null; // Deselect dropdown if creating
    } else {
      this.resetNewAccountForm();
    }
  }

  saveNewAccount() {
    if (!this.newAccount.name?.trim() || !this.newAccount.type?.trim()) {
      return;
    }

    const detail = this.isAddingAccountDetail &&
      (this.newAccountDetail.name?.trim() || this.newAccountDetail.type?.trim())
      ? { ...this.newAccountDetail }
      : undefined;

    const createDto: CreateOrSelectAccountDto = {
      name: this.newAccount.name.trim(),
      type: this.newAccount.type.trim(),
      accountDetail: detail,
      accountDetailId: detail ? 0 : undefined
    };

    // Emit to parent
    this.accountSelected.emit(createDto);

    // Add to dropdown list (optional)
    this.accounts.push({
      accountId: 0,
      name: createDto.name!,
      type: createDto.type!,
      accountDetail: detail ? { accountDetailId: 0, ...detail } : undefined,
      accountDetailId: detail ? 0 : undefined
    });

    this.selectedAccountId = 0;
    this.isCreatingAccount = false;
    this.resetNewAccountForm();
  }

  resetNewAccountForm() {
    this.newAccount = { name: '', type: '', accountDetailId: undefined };
    this.newAccountDetail = {
      name: '',
      type: '',
      mcNumber: '',
      dotNumber: '',
      isShareable: false
    };
    this.isAddingAccountDetail = false;
  }
}