import { CommonModule } from '@angular/common';
import { Component, EventEmitter, HostListener, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-on-behalf-of-selector',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './on-behalf-of-selector.component.html',
  styleUrl: './on-behalf-of-selector.component.css'
})
export class OnBehalfOfSelectorComponent implements OnInit {
  @Output() userSelected = new EventEmitter<GetUserDto | null>();

  private allUsers: GetUserDto[] = [];
  filteredUsers: GetUserDto[] = [];
  selectedUser: GetUserDto | null = null;
  searchText = '';
  isDropdownOpen = false;

  private readonly LIMIT = 10;

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.userService.getSalesPeople().subscribe(users => {
      this.allUsers = users ?? [];
    });
  }

  onFocus(): void {
    this.isDropdownOpen = true;
    this.filter();
  }

  onSearch(): void {
    this.isDropdownOpen = true;
    this.filter();
  }

  private filter(): void {
    const term = this.searchText.trim().toLowerCase();
    this.filteredUsers = this.allUsers
      .filter(u => {
        const name = `${u.firstName} ${u.lastName}`.toLowerCase();
        const email = u.email?.toLowerCase() ?? '';
        return !term || name.includes(term) || email.includes(term);
      })
      .slice(0, this.LIMIT);
  }

  selectUser(user: GetUserDto): void {
    this.selectedUser = user;
    this.searchText = '';
    this.isDropdownOpen = false;
    this.filteredUsers = [];
    this.userSelected.emit(user);
  }

  clearSelection(): void {
    this.selectedUser = null;
    this.searchText = '';
    this.isDropdownOpen = false;
    this.userSelected.emit(null);
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event): void {
    const target = event.target as HTMLElement;
    if (!target.closest('.behalf-selector')) {
      this.isDropdownOpen = false;
    }
  }
}
