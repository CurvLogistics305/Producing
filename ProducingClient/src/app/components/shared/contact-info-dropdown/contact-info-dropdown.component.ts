import { NgFor, NgIf } from '@angular/common';
import { Component, ElementRef, EventEmitter, HostListener, Input, OnInit, Output, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { ContactInfoService } from 'src/services/components/contactInfo/contact-info.service';

@Component({
  selector: 'app-contact-info-dropdown',
  standalone: true,
  imports: [
    FormsModule,
    NgIf,
    NgFor
  ],
  templateUrl: './contact-info-dropdown.component.html',
  styleUrl: './contact-info-dropdown.component.css'
})
export class ContactInfoDropdownComponent implements OnInit {
  @Input() contactInfoId: number | null = null;

  @Output() valueChange = new EventEmitter<number | null>();

  @ViewChild('dropdownContainer') dropdownContainer!: ElementRef;

  contactInfos: GetContactInfoDto[] = [];
  filteredContactInfos: GetContactInfoDto[] = [];

  selectedContactInfo: GetContactInfoDto | null = null;
  searchTerm: string = '';
  dropdownOpen = false;

  constructor(private contactInfoService: ContactInfoService,
    private elementRef: ElementRef
  ) { }

  ngOnInit(): void {
    this.loadContactInfos();
  }

  loadContactInfos() {
    this.contactInfoService.getAllContactInfos().subscribe((data) => {
      this.contactInfos = data;
      this.filteredContactInfos = [...this.contactInfos];

      if (this.contactInfoId) {
        this.selectedContactInfo = this.contactInfos.find(c => c.contactInfoId === this.contactInfoId) || null;
      }
    });
  }

  toggleDropdown() {
    this.dropdownOpen = !this.dropdownOpen;
    if (!this.dropdownOpen) {
      this.searchTerm = '';
      this.filteredContactInfos = [...this.contactInfos];
    }
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: MouseEvent) {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.dropdownOpen = false;
    }
  }

  filterContactInfos() {
    if (!this.dropdownOpen) return;
    const search = this.searchTerm.trim().toLowerCase();
    this.filteredContactInfos = search
      ? this.contactInfos.filter(ci => ci.name.toLowerCase().includes(search))
      : [...this.contactInfos];
  }

  selectContactInfo(contactInfo: GetContactInfoDto) {
    this.selectedContactInfo = contactInfo;
    this.contactInfoId = contactInfo.contactInfoId;
    //NOTE: mos duhet me kthy ne Id jo objektin
    this.valueChange.emit(this.contactInfoId);
    this.dropdownOpen = false;
  }

  clearSelection() {
    this.selectedContactInfo = null;
    this.contactInfoId = null;
    this.valueChange.emit(this.contactInfoId);
    this.dropdownOpen = false;
    this.searchTerm = '';
    this.filteredContactInfos = [...this.contactInfos];
  }
}