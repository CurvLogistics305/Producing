import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router } from '@angular/router';
import { BehaviorSubject, debounceTime, distinctUntilChanged, Subject, switchMap, takeUntil } from 'rxjs';
import { UserService } from 'src/services/shared/user.service';
import { GetDocumentDto } from 'src/DTOs/document/getDocumentDto';
import { DocumentQueryParameters } from 'src/DTOs/document/queryParameters/documentQueryParameters';
import { AppFile } from 'src/models/global/appFile';
import { DocumentService } from 'src/services/components/documents/document.service';
import { DocTypeService } from 'src/services/components/documents/doc-type.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { DocumentViewerComponent } from '../shared/document-viewer/document-viewer.component';
import { EntityListComponent } from '../shared/list/entity-list/entity-list.component';
import { DeleteConfirmationComponent } from '../shared/modals/delete-confirmation/delete-confirmation.component';
import { CardSectionDef } from '../shared/types/card.types';
import { ChildRowConfig } from '../shared/types/child-row.types';
import { EntityActionsConfig } from '../shared/types/entity-actions-config.types';
import { FilterConfig } from '../shared/types/filter.types';
import { TableColumnDef } from '../shared/types/table.types';

@Component({
  standalone: true,
  selector: 'app-documents',
  templateUrl: './documents.component.html',
  styleUrls: ['./documents.component.css'],
  imports: [
    EntityListComponent,
    FormsModule,
    MatTooltipModule
  ]
})
export class DocumentsComponent implements OnInit, OnDestroy {
  documentIdSelector = (d: GetDocumentDto) => d.documentId;

  private destroy$ = new Subject<void>();
  private query$ = new BehaviorSubject<Record<string, any>>({});

  documents: GetDocumentDto[] = [];
  totalCount = 0;
  loading = false;

  viewMode: 'table' | 'card' = 'table';

  searchTerm = '';
  pageIndex = 0;
  pageSize = 10;
  sortField = 'createdDate';
  sortDirection: 'asc' | 'desc' = 'desc';

  documentActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: false,
    builder: false,
    print: false
  };

  filters: FilterConfig[] = [
    { key: 'title', label: 'Title', type: 'text' },
    { key: 'docTypeId', label: 'Type', type: 'dropdown', options: [] }
  ];

  columns: TableColumnDef[] = [
    { field: 'title', label: 'Title', sortable: true, isLink: true },
    {
      field: 'docType',
      label: 'Type',
      sortable: true,
      accessor: d => d.docType?.type ?? 'N/A'
    },
    {
      field: 'fileCount',
      label: 'Files',
      accessor: d => d.fileCount ?? 0
    },
    {
      field: 'createdBy',
      label: 'Created By',
      sortable: true,
      accessor: d => d.createdBy ? `${d.createdBy.firstName} ${d.createdBy.lastName}` : '-'
    },
    {
      field: 'createdDate',
      label: 'Created',
      sortable: true,
      accessor: row => this.datePipe.transform(row.createdDate, 'M/d/yyyy, h:mm a') ?? '-'
    },
    {
      field: 'updatedBy',
      label: 'Updated By',
      sortable: true,
      accessor: d => d.updatedBy ? `${d.updatedBy.firstName} ${d.updatedBy.lastName}` : '-'
    },
    {
      field: 'lastUpdatedOn',
      label: 'Updated',
      sortable: true,
      accessor: row => this.datePipe.transform(row.lastUpdatedOn, 'M/d/yyyy, h:mm a') ?? '-'
    },
    { field: 'actions', label: 'Options', sortable: false }
  ];

  cardSections: CardSectionDef<GetDocumentDto>[] = [
    { section: 'header', accessor: d => d.title },
    {
      section: 'badge',
      accessor: d => d.docType?.type ?? '-',
      className: 'bg-blue-100 text-blue-700',
      icon: 'fa-file-lines'
    },
    {
      section: 'body',
      accessor: d => `Files: ${d.fileCount}`,
      icon: 'fa-paperclip'
    },
    {
      section: 'footer',
      accessor: d => `Created: ${this.formatHelper(d.createdDate)}`,
      icon: 'fa-calendar'
    },
    {
      section: 'footer',
      accessor: d => `Updated: ${this.formatHelper(d.lastUpdatedOn)}`,
      icon: 'fa-clock'
    }
  ];

  childRowConfig: ChildRowConfig<GetDocumentDto, AppFile> = {
    enabled: true,
    getChildren: doc => this.filesMap.get(doc.documentId) ?? [],
    titleAccessor: file => file.fileName,
    onChildClick: file => this.openFile(file)
  };

  filesMap = new Map<number, AppFile[]>();
  private loadingRows = new Set<number>();

  constructor(
    private documentService: DocumentService,
    private docTypeService: DocTypeService,
    private fileService: FileService,
    private dialog: MatDialog,
    private datePipe: DatePipe,
    private router: Router,
    private cdr: ChangeDetectorRef,
    private userService: UserService
  ) { }

  ngOnInit(): void {
    this.userService.currentUser$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.documentActions = { ...this.documentActions, delete: this.userService.hasRole('Accountant') };
    });

    this.loadFilterOptions();

    this.documentService.documents$
      .pipe(takeUntil(this.destroy$))
      .subscribe(documents => (this.documents = documents));

    this.documentService.totalCount$
      .pipe(takeUntil(this.destroy$))
      .subscribe(totalCount => (this.totalCount = totalCount));

    this.documentService.loading$
      .pipe(takeUntil(this.destroy$))
      .subscribe(loading => (this.loading = loading));

    this.query$
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        switchMap(filters => {
          const params: DocumentQueryParameters = {
            pageNumber: this.pageIndex + 1,
            pageSize: this.pageSize,
            sortBy: this.sortField,
            sortDirection: this.sortDirection,
            searchTerm: this.searchTerm,
            title: filters['title'] ?? '',
            docTypeId: filters['docTypeId']
          };

          return this.documentService.getPagedDocuments(params);
        }),
        takeUntil(this.destroy$)
      )
      .subscribe();

    this.query$.next({});
  }

  onToggleView(mode: 'table' | 'card') {
    this.viewMode = mode;
  }

  loadFilterOptions(): void {
    this.docTypeService.getAllDocTypes()
      .pipe(takeUntil(this.destroy$))
      .subscribe(types => {
        const filter = this.filters.find(f => f.key === 'docTypeId');
        if (filter) {
          filter.options = types.map(type => ({
            label: type.type,
            value: type.docTypeId
          }));
        }
      });
  }

  onSearchChanged(term: string) {
    this.searchTerm = term;
    this.pageIndex = 0;
    this.query$.next({ ...this.query$.value });
  }

  onFilterChanged(filters: Record<string, any>) {
    this.pageIndex = 0;
    this.query$.next(filters);
  }

  onSortChanged(sort: { field: string; direction: 'asc' | 'desc' }) {
    this.sortField = sort.field;
    this.sortDirection = sort.direction;
    this.query$.next({ ...this.query$.value, __sortTick: Date.now() });
  }

  onPageChanged(page: { pageNumber: number; pageSize: number }) {
    this.pageIndex = page.pageNumber - 1;
    this.pageSize = page.pageSize;

    this.query$.next({
      ...this.query$.value,
      __pageTick: Date.now()
    });
  }

  onCreateClicked() {
    this.router.navigate(['/documents/create']);
  }

  onDocumentClick(documentId: number) {
    this.router.navigate(['/documents/view', documentId]);
  }

  onEditDocument(document: GetDocumentDto) {
    this.router.navigate(['/documents/edit', document.documentId]);
  }

  onDeleteDocument(document: GetDocumentDto): void {
    const ref = this.dialog.open(DeleteConfirmationComponent, {
      data: {
        entityType: 'Document',
        entityName: document.title ?? `#${document.documentId}`
      },
      panelClass: 'rounded-dialog'
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;

      this.documentService.deleteDocument(document.documentId).subscribe(() => {
        this.documentService.invalidateCache();
        this.query$.next({ ...this.query$.value, __pageTick: Date.now() });
      });
    });
  }

  onSelectionChanged(selected: GetDocumentDto[]) {
    void selected;
  }

  loadFilesForDocument(doc: GetDocumentDto) {
    if (this.loadingRows.has(doc.documentId)) return;

    this.loadingRows.add(doc.documentId);
    this.fileService.getFilesByDocumentId(doc.documentId)
      .subscribe({
        next: files => {
          this.filesMap.set(doc.documentId, files);
          this.loadingRows.delete(doc.documentId);
          this.childRowConfig = { ...this.childRowConfig };
          this.cdr.markForCheck();
        },
        error: () => {
          this.filesMap.set(doc.documentId, []);
          this.loadingRows.delete(doc.documentId);
          this.childRowConfig = { ...this.childRowConfig };
          this.cdr.markForCheck();
        }
      });
  }

  openFile(file: AppFile) {
    const fileUrl = this.fileService.constructFileUrl(file.filePath);

    this.dialog.open(DocumentViewerComponent, {
      data: { fileUrl, contentType: file.contentType },
      width: '80%',
      height: '80%',
    });
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private formatHelper(dateValue?: string | Date): string {
    if (!dateValue) return '-';

    const date = typeof dateValue === 'string' ? new Date(dateValue) : dateValue;

    return new Intl.DateTimeFormat(undefined, {
      month: 'short',
      day: 'numeric',
      year: 'numeric',
      hour: 'numeric',
      minute: '2-digit'
    }).format(date);
  }
}
