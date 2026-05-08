import { Component, OnDestroy, OnInit } from '@angular/core';
import { GetDocumentInstanceDto } from 'src/DTOs/document/documentInstance/getDocumentInstanceDto';
import { DocumentInstanceQueryParameters } from 'src/DTOs/document/documentInstance/queryParameters/documentInstanceQueryParameters';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { EntityListComponent } from '../../shared/list/entity-list/entity-list.component';
import { environment } from 'src/environments/environment';
import { TableColumnDef } from '../../shared/types/table.types';
import { DocumentViewerComponent } from '../document-viewer/document-viewer.component';
import { MatDialog } from '@angular/material/dialog';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { AppFile } from 'src/models/global/appFile';
import { InvoiceGeneratorComponent } from '../template-generators/invoice-generator/invoice-generator.component';
import { CommonModule } from '@angular/common';
import { Subject, takeUntil } from 'rxjs';
import { BolGeneratorComponent } from '../template-generators/bol-generator/bol-generator.component';
import { PassingGeneratorComponent } from '../template-generators/passing-generator/passing-generator.component';

@Component({
  selector: 'app-document-instances',
  imports: [
    CommonModule,
    EntityListComponent,
    InvoiceGeneratorComponent,
    BolGeneratorComponent,
    PassingGeneratorComponent
  ],
  templateUrl: './document-instances.component.html',
  styleUrl: './document-instances.component.css',
  standalone: true
})
export class DocumentInstancesComponent implements OnInit, OnDestroy {
  // @Input() orderId!: number;

  instances: GetDocumentInstanceDto[] = [];
  totalCount = 0;
  loading = false;

  // one flag handles all generator states
  activeGenerator: 'invoice' | 'bol' | 'passing' | null = null;

  private destroy$ = new Subject<void>();

  query: DocumentInstanceQueryParameters =
    createDefaultQueryParams<DocumentInstanceQueryParameters>();

  viewMode: 'table' | 'card' = 'table';

  columns: TableColumnDef[] = [
    { field: 'title', label: 'Title', sortable: true, isLink: true },
    { field: 'templateName', label: 'Template', sortable: true },
    { field: 'status', label: 'Status' },
    { field: 'createdDate', label: 'Created Date', sortable: true },
    {
      field: 'actions',
      label: 'Actions',
      accessor: (d) => `
      <button class="table-btn view" title="View">
        <i class="fa fa-eye"></i>
      </button>
      <button class="table-btn download" title="Download">
        <i class="fa fa-download"></i>
      </button>
    `,
    },
  ];

  constructor(private instanceService: DocumentInstanceService,
    private fileService: FileService,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void {
    // reactive store
    this.instanceService.instances$
      .pipe(takeUntil(this.destroy$))
      .subscribe(instances => (this.instances = instances));

    this.instanceService.totalCount$
      .pipe(takeUntil(this.destroy$))
      .subscribe(count => (this.totalCount = count));

    this.instanceService.loading$
      .pipe(takeUntil(this.destroy$))
      .subscribe(isLoading => (this.loading = isLoading));

    //first load
    this.loadInstances();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadInstances(): void {
    this.loading = true;
    this.instanceService.getPagedInstances(this.query).subscribe({
      next: (res) => {
        this.instances = res.items;
        this.totalCount = res.totalCount;
        this.loading = false;
      },
      error: () => (this.loading = false),
    });
  }
  // loadInstances(): void {
  //   this.loading = true;
  //   this.instanceService.getPagedInstancesByOrder(
  //     this.orderId,
  //     this.query
  //   ).subscribe({
  //     next: res => {
  //       this.instances = res.items;
  //       this.totalCount = res.totalCount;
  //       this.loading = false;
  //     },
  //     error: () => this.loading = false,
  //   });
  // }

  onSearch(term: string): void {
    this.query.searchTerm = term;
    this.query.pageNumber = 1;
    this.loadInstances();
  }

  onPageChanged(event: { pageNumber: number; pageSize: number }): void {
    this.query.pageNumber = event.pageNumber;
    this.query.pageSize = event.pageSize;
    this.loadInstances();
  }

  onSortChanged(event: { field: string; direction: 'asc' | 'desc' }): void {
    this.query.sortBy = event.field;
    this.query.sortDirection = event.direction;
    this.loadInstances();
  }

  // ===== Generator handling =====
  toggleGenerator(type?: 'invoice' | 'bol' | 'passing') {
    this.activeGenerator = this.activeGenerator === type ? null : type ?? null;
  }

  handleGenerated() {
    this.activeGenerator = null;
    this.loadInstances(); // refresh list after generation
  }

  // ===== File actions =====
  download(d: GetDocumentInstanceDto) {
    window.open(`${environment.apiUrl}/api/files/download/${d.fileId}`, '_blank');
  }

  onViewClicked(instance: GetDocumentInstanceDto) {
    if (!instance.filePath) {
      console.error('Instance has no file path.');
      return;
    }

    const fileUrl = this.fileService.constructFileUrl(instance.filePath);
    const contentType = 'application/pdf';

    this.dialog.open(DocumentViewerComponent, {
      data: { fileUrl, contentType },
      width: '80%',
      height: '80%',
    });
  }
}