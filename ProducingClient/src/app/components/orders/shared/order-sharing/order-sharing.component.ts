import { CommonModule } from '@angular/common';
import { Component, EventEmitter, HostListener, Input, OnChanges, OnInit, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommissionEditorComponent } from 'src/app/components/shared/commission-editor/commission-editor.component';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-order-sharing',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    // CommissionEditorComponent
  ],
  templateUrl: './order-sharing.component.html',
  styleUrl: './order-sharing.component.css'
})
export class OrderSharingComponent implements OnInit, OnChanges {

  @Input() initialUserIds: string[] = [];

  allUsers: GetUserDto[] = [];
  @Output() usersChanged = new EventEmitter<string[]>();

  isExpanded = false;
  isDropdownOpen = false;

  searchText = '';
  filteredUsers: GetUserDto[] = [];
  selectedUsers: GetUserDto[] = [];

  private readonly INITIAL_LIMIT = 10;

  constructor(private userService: UserService) { }

  ngOnInit() {
    this.userService.getSalesPeople().subscribe(users => {
      this.allUsers = users ?? [];
      this.syncSelectedUsersFromInput();
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['initialUserIds'] && this.allUsers.length) {
      this.syncSelectedUsersFromInput();
    }
  }

  private syncSelectedUsersFromInput() {
    if (!this.allUsers.length) return;

    const nextSelectedUsers = this.allUsers.filter(u =>
      this.initialUserIds?.includes(u.userId)
    );

    const currentIds = this.selectedUsers.map(u => u.userId).sort();
    const nextIds = nextSelectedUsers.map(u => u.userId).sort();

    const sameSelection =
      currentIds.length === nextIds.length &&
      currentIds.every((id, index) => id === nextIds[index]);

    if (sameSelection) return;

    this.selectedUsers = nextSelectedUsers;
    this.isExpanded = this.selectedUsers.length > 0;
    this.searchText = '';
    this.filteredUsers = [];
    this.emitUsers();
  }

  // -------------------------
  // Toggle
  // -------------------------
  toggleSharing() {
    this.isExpanded = !this.isExpanded;

    if (this.isExpanded) {
      this.loadInitialUsers();
    } else {
      this.closeDropdown();
    }
  }

  openDropdown() {
    this.isDropdownOpen = true;
    this.loadInitialUsers();
  }

  closeDropdown() {
    this.isDropdownOpen = false;
  }

  // -------------------------
  // Initial Suggestions
  // -------------------------
  private loadInitialUsers() {
    const currentUserId = this.userService.currentUserValue?.userId;

    this.filteredUsers = this.allUsers
      .filter(u =>
        u.userId !== currentUserId &&
        !this.selectedUsers.some(s => s.userId === u.userId)
      )
      .slice(0, this.INITIAL_LIMIT);
  }

  // -------------------------
  // Search
  // -------------------------
  onSearch() {
    const term = this.searchText.trim().toLowerCase();
    const currentUserId = this.userService.currentUserValue?.userId;

    if (!term) {
      this.loadInitialUsers();
      return;
    }

    this.filteredUsers = this.allUsers
      .filter(u => {
        const fullName = `${u.firstName} ${u.lastName}`.toLowerCase();
        const email = u.email?.toLowerCase() ?? '';

        const matches =
          fullName.includes(term) || email.includes(term);

        const notSelected =
          !this.selectedUsers.some(s => s.userId === u.userId);

        const notSelf = u.userId !== currentUserId;

        return matches && notSelected && notSelf;
      })
      .slice(0, this.INITIAL_LIMIT);
  }

  // -------------------------
  // Select
  // -------------------------
  selectUser(user: GetUserDto) {
    const exists = this.selectedUsers.some(u => u.userId === user.userId);
    if (exists) return;

    this.selectedUsers.push(user);

    this.searchText = '';
    this.filteredUsers = [];

    this.closeDropdown();

    this.emitUsers();
  }

  // -------------------------
  // Remove
  // -------------------------
  removeUser(userId: string) {
    this.selectedUsers = this.selectedUsers.filter(u => u.userId !== userId);

    this.emitUsers();
  }

  // -------------------------
  // Emit
  // -------------------------
  private emitUsers() {
    this.usersChanged.emit(this.selectedUsers.map(u => u.userId));
  }
  
  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event) {
    const target = event.target as HTMLElement;

    if (!target.closest('.search-box')) {
      this.closeDropdown();
    }
  }
}
