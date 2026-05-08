import { NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateAuthorityDto } from 'src/DTOs/carriers/authority/createAuthorityDto';
import { CreateOrSelectAuthorityDto } from 'src/DTOs/carriers/authority/createOrSelectAuthorityDto';
import { GetAuthorityDto } from 'src/DTOs/carriers/authority/getAuthorityDto';
import { AuthorityService } from 'src/services/components/carriers/authority.service';

@Component({
  selector: 'app-authority-selector',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './authority-selector.component.html',
  styleUrl: './authority-selector.component.css'
})
export class AuthoritySelectorComponent implements OnInit {
  authorities: GetAuthorityDto[] = [];
  selectedAuthorityId?: number;
  selectedAuthority?: GetAuthorityDto | null = null;

  isCreatingAuthority = false;

  newAuthority: CreateAuthorityDto = {
    commonAuthority: '',
    contractAuthority: ''
  };

  @Output() authoritySelected = new EventEmitter<CreateOrSelectAuthorityDto>();

  constructor(private authorityService: AuthorityService) { }

  ngOnInit(): void {
    this.loadAuthorities();
  }

  loadAuthorities(): void {
    this.authorityService.getAllAuthorities().subscribe({
      next: (authorities) => (this.authorities = authorities),
      error: () => console.error('Failed to load authorities.'),
    });
  }

  onSelectAuthority(): void {
    const found = this.authorities.find(a => a.authorityId === this.selectedAuthorityId);
    if (found) {
      this.authoritySelected.emit({ authorityId: found.authorityId });
    }
  }

  toggleCreateAuthority() {
    this.isCreatingAuthority = !this.isCreatingAuthority;
  }

  saveNewAuthority(): void {
    if (!this.newAuthority.commonAuthority || !this.newAuthority.contractAuthority) {
      console.error('Common Authority and Contract Authority are required.');
      return;
    }

    const newDto: CreateOrSelectAuthorityDto = {
      commonAuthority: this.newAuthority.commonAuthority,
      contractAuthority: this.newAuthority.contractAuthority
    };

    // Add to list and set as selected
    const tempAuthority: GetAuthorityDto = {
      authorityId: 0, // Temp ID
      commonAuthority: newDto.commonAuthority,
      contractAuthority: newDto.contractAuthority
    };

    this.authorities.push(tempAuthority);
    this.selectedAuthorityId = tempAuthority.authorityId;

    this.authoritySelected.emit(newDto);

    // Reset form
    this.newAuthority = { commonAuthority: '', contractAuthority: '' };
    this.isCreatingAuthority = false;
  }
}
