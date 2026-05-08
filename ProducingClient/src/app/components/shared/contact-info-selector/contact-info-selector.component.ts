import { NgIf, NgFor } from "@angular/common";
import { Component, OnInit, Input, Output, EventEmitter, ElementRef, HostListener } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { MatDialog } from "@angular/material/dialog";
import { GetContactInfoDto } from "src/DTOs/contacts/contactInfo/getContactInfoDto";
import { ContactInfoService } from "src/services/components/contactInfo/contact-info.service";

@Component({
  selector: 'app-contact-info-selector',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './contact-info-selector.component.html',
  styleUrl: './contact-info-selector.component.css'
})
//NOTE: TO BE REMOVED
export class ContactInfoSelectorComponent implements OnInit {
  @Input() existingContactInfo?: GetContactInfoDto | null;
  @Output() contactInfoSelected = new EventEmitter<GetContactInfoDto | null>();
  @Output() contactInfoIdSelected = new EventEmitter<number>();

  searchQuery = '';
  contactInfos: GetContactInfoDto[] = [];
  filteredContactInfos: GetContactInfoDto[] = [];
  selectedContactInfo: GetContactInfoDto | null = null;
  dropdownOpen = false;

  constructor(
    private dialog: MatDialog,
    private contactInfoService: ContactInfoService,
    private elementRef: ElementRef
  ) { }

  // ngOnInit(): void {
  //   this.loadContactInfos();
  // }
  ngOnInit(): void {
    this.contactInfoService.loadContactInfos();
    this.contactInfoService.contactInfos$.subscribe(contactInfos => {
      this.contactInfos = contactInfos ?? [];
      this.filteredContactInfos = [...this.contactInfos];
    });
  }

  loadContactInfos(): void {
    this.contactInfoService.getAllContactInfos().subscribe({
      next: (contactInfos) => {
        this.contactInfos = contactInfos;
        this.filteredContactInfos = contactInfos; // Initialize filtered list
      },
      error: () => console.error('Failed to load contact infos.')
    });
  }

  toggleDropdown() {
    this.dropdownOpen = !this.dropdownOpen;
    if (!this.dropdownOpen) {
      this.searchQuery = ''; // Reset search when closed
      this.filteredContactInfos = [...this.contactInfos]; // Restore full list
    }
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event) {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.dropdownOpen = false;
    }
  }

  onSearch(): void {
    if (!this.dropdownOpen) return;
    const search = this.searchQuery.trim().toLowerCase();
    this.filteredContactInfos = search
      ? this.contactInfos.filter(contactInfo =>
        contactInfo.name.toLowerCase().includes(search) ||
        contactInfo.title?.toLowerCase().includes(search)
      )
      : [...this.contactInfos];
  }

  onSelect(contactInfo: GetContactInfoDto): void {
    this.selectedContactInfo = contactInfo;
    this.contactInfoSelected.emit(contactInfo);
    this.contactInfoIdSelected.emit(contactInfo.contactInfoId);
    this.dropdownOpen = false; // Close dropdown after selection
  }

  clearSelection() {
    this.selectedContactInfo = null;
    this.contactInfoSelected.emit(null);
    this.dropdownOpen = false;
    this.searchQuery = '';
    this.filteredContactInfos = [...this.contactInfos]; // Reset contact list
  }

  openContactInfoManager(): void {
    // const dialogRef = this.dialog.open(ContactInfoManagerComponent, {
    //   width: '800px',
    //   height: '600px',
    //   data: { existingContactInfo: null } // Pass null to create a new record
    // });

    // Listen for the contactInfoPrepared event
    // dialogRef.componentInstance.contactInfoPrepared.subscribe((profilePayload: ProfilePayload) => {
    //   if (profilePayload) {
    //     // Add the new contact info to the local list
    //     this.contactInfos.push(profilePayload.contactInfo);
    //     this.filteredContactInfos = [...this.contactInfos]; // Update the filtered list

    //     // Automatically select the new contact info
    //     this.onSelect(profilePayload.contactInfo);

    //     this.contactInfoService.refreshContactInfos();

    //     // Close the modal
    //     dialogRef.close();
    //   }
    // });
  }

  // openContactInfoManagerOLD(): void {
  //   const dialogRef = this.dialog.open(ContactInfoManagerComponent, {
  //     width: '800px',
  //     height: '600px',
  //     data: { existingContactInfo: null } // Pass null to create a new record
  //   });

  //   // Listen for the contactInfoCreated event
  //   dialogRef.componentInstance.contactInfoCreated.subscribe((result: GetContactInfoDto) => {
  //     if (result) {
  //       this.contactInfos.push(result); // Add the new contact info to the local list
  //       this.filteredContactInfos = [...this.contactInfos]; // Update the filtered list
  //       this.onSelect(result); // Automatically select the new contact info
  //     }
  //   });
  // }
}