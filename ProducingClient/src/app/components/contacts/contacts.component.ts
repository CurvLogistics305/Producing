import { DatePipe } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { ContactInfoQueryParameters } from 'src/DTOs/contacts/contactInfo/queryParameters/contactInfoQueryParameters';
import { ContactInfoService } from 'src/services/components/contactInfo/contact-info.service';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { DeleteConfirmationComponent } from '../shared/modals/delete-confirmation/delete-confirmation.component';
import { EntityActionsConfig } from '../shared/types/entity-actions-config.types';
import { FilterConfig } from '../shared/types/filter.types';
import { TableColumnDef } from '../shared/types/table.types';
import { CardSectionDef } from '../shared/types/card.types';
import { EntityListComponent } from '../shared/list/entity-list/entity-list.component';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-contacts',
  standalone: true,
  imports: [
    MatTooltipModule,
    EntityListComponent,
    FormsModule,
  ],
  templateUrl: './contacts.component.html',
  styleUrl: './contacts.component.css',
})
export class ContactsComponent implements OnInit, OnDestroy {
  private readonly destroy$ = new Subject<void>();

  viewMode: 'table' | 'card' = 'table';

  contactsActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: false,
    builder: false,
    print: false
  };

  filters: FilterConfig[] = [
    { key: 'name', label: 'Name', type: 'text' },
    { key: 'title', label: 'Title', type: 'text' },
    { key: 'nickName', label: 'NickName', type: 'text' },
    { key: 'dateOfBirth', label: 'Date of Birth', type: 'date-range' },
  ];

  cardSections: CardSectionDef<GetContactInfoDto>[] = [
    {
      section: 'header',
      type: 'text',
      accessor: c => c.name || `Contact #${c.contactInfoId}`,
      className: 'text-lg font-semibold text-gray-900'
    },
    {
      section: 'header',
      type: 'text',
      accessor: c => c.title || c.nickName || '',
      className: 'text-sm text-gray-500'
    },
    {
      section: 'header',
      type: 'badge',
      accessor: c => this.getInitials(c.name),
      className: 'bg-blue-100 text-blue-700 rounded-full w-10 h-10 flex items-center justify-center'
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Email',
      icon: 'fa-envelope',
      value: c => this.getPrimaryEmail(c)
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Phone',
      icon: 'fa-phone',
      value: c => this.getPrimaryPhone(c)
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Location',
      icon: 'fa-location-dot',
      value: c => this.getPrimaryLocation(c)
    },
    {
      section: 'body',
      type: 'pair',
      label: 'DOB',
      icon: 'fa-cake-candles',
      value: c =>
        c.dateOfBirth
          ? this.datePipe.transform(c.dateOfBirth, 'mediumDate')
          : '-'
    },
    {
      section: 'footer',
      type: 'pair',
      label: 'Created',
      icon: 'fa-calendar-plus',
      value: c => this.formatHelper(c.createdDate)
    },
    {
      section: 'footer',
      type: 'pair',
      label: 'Updated',
      icon: 'fa-clock',
      value: c => this.formatHelper(c.lastUpdatedOn)
    }
  ];

  columns: TableColumnDef[] = [
    { field: 'name', label: 'Name', sortable: true, isLink: true },
    { field: 'title', label: 'Title', sortable: true },
    { field: 'nickName', label: 'NickName', sortable: true },
    {
      field: 'primaryEmail',
      label: 'Email',
      accessor: c => this.getPrimaryEmail(c),
    },
    {
      field: 'primaryPhone',
      label: 'Phone',
      accessor: c => this.getPrimaryPhone(c),
    },
    {
      label: 'Options',
      field: 'actions',
      sortable: false,
    },
  ];

  contactInfos: GetContactInfoDto[] = [];

  totalCount = 0;
  loading = false;

  searchTerm = '';
  pageIndex = 0;
  pageSize = 10;
  sortField = 'createdDate';
  sortDirection: 'asc' | 'desc' = 'desc';

  constructor(
    private readonly contactInfoService: ContactInfoService,
    private readonly datePipe: DatePipe,
    private readonly router: Router,
    private readonly dialog: MatDialog,
    private readonly userService: UserService
  ) { }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  ngOnInit(): void {
    this.userService.currentUser$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.contactsActions = { ...this.contactsActions, delete: this.userService.hasRole('Accountant') };
    });

    this.fetchContactInfos();
  }

  fetchContactInfos(filters: Record<string, unknown> = {}): void {
    this.loading = true;

    const params = createDefaultQueryParams<ContactInfoQueryParameters>({
      searchTerm: this.searchTerm,
      pageNumber: this.pageIndex + 1,
      pageSize: this.pageSize,
      sortBy: this.sortField,
      sortDirection: this.sortDirection,
      ...filters,
    });

    this.contactInfoService.getPagedContactInfos(params).subscribe({
      next: (res) => {
        this.contactInfos = res.items;
        this.totalCount = res.totalCount;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      },
    });
  }

  onToggleView(mode: 'table' | 'card'): void {
    this.viewMode = mode;
  }

  onSearchChanged(query: string): void {
    this.searchTerm = query;
    this.pageIndex = 0;
    this.fetchContactInfos();
  }

  onFilterChanged(filters: Record<string, unknown>): void {
    this.pageIndex = 0;
    this.fetchContactInfos(this.expandDateRanges(filters));
  }

  private expandDateRanges(filters: Record<string, any>): Record<string, any> {
    const result: Record<string, any> = {};
    for (const [key, value] of Object.entries(filters)) {
      if (value && typeof value === 'object' && ('from' in value || 'to' in value)) {
        if (value.from) result[`${key}From`] = value.from;
        if (value.to) result[`${key}To`] = value.to;
      } else {
        result[key] = value;
      }
    }
    return result;
  }

  onSortChanged(sort: { field: string; direction: 'asc' | 'desc' }): void {
    this.sortField = sort.field;
    this.sortDirection = sort.direction;
    this.fetchContactInfos();
  }

  onPageChanged(event: { pageNumber: number; pageSize: number }): void {
    this.pageIndex = event.pageNumber - 1;
    this.pageSize = event.pageSize;
    this.fetchContactInfos();
  }

  onCreateClicked(): void {
    this.router.navigate(['/contacts/create']);
  }

  onContactInfoClick(contactInfoId: number): void {
    this.router.navigate(['/contacts/view', contactInfoId]);
  }

  onEditContact(contact: GetContactInfoDto): void {
    this.router.navigate(['/contacts/edit', contact.contactInfoId]);
  }

  onDeleteContact(contact: GetContactInfoDto): void {
    const ref = this.dialog.open(DeleteConfirmationComponent, {
      data: {
        entityType: 'Contact',
        entityName: contact.name ?? `#${contact.contactInfoId}`
      },
      panelClass: 'rounded-dialog'
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) {
        return;
      }

      this.contactInfoService.deleteContactInfo(contact.contactInfoId).subscribe(() => {
        this.fetchContactInfos();
      });
    });
  }

  onSelectionChanged(selected: GetContactInfoDto[]): void {
    console.log('Selected rows:', selected);
  }

  getPrimaryEmail(contact: GetContactInfoDto): string {
    const email = contact.emails?.find(x => x.isPrimary) ?? contact.emails?.[0];
    return email?.emailAddress ?? '-';
  }

  getPrimaryPhone(contact: GetContactInfoDto): string {
    const phone = contact.phones?.find(x => x.isPrimary) ?? contact.phones?.[0];
    return phone?.number ?? '-';
  }

  getPrimaryLocation(contact: GetContactInfoDto): string {
    const address = contact.addresses?.find(x => x.isPrimary) ?? contact.addresses?.[0];

    if (!address) {
      return '-';
    }

    const parts = [address.city, address.state].filter(part => !!part?.trim());
    return parts.length > 0 ? parts.join(', ') : '-';
  }

  getInitials(name?: string): string {
    if (!name) {
      return '?';
    }

    return name
      .trim()
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map(part => part[0].toUpperCase())
      .join('');
  }

  formatHelper(value?: string | Date | null): string {
    if (!value) {
      return '-';
    }

    const date = typeof value === 'string' ? new Date(value) : value;

    if (Number.isNaN(date.getTime())) {
      return '-';
    }

    return new Intl.DateTimeFormat(undefined, {
      month: 'short',
      day: 'numeric',
      year: 'numeric',
      hour: 'numeric',
      minute: '2-digit'
    }).format(date);
  }
}
