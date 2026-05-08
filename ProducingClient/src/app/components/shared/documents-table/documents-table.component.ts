import { CommonModule, NgFor, NgIf, SlicePipe } from '@angular/common';
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { GetDocumentInstanceDto } from 'src/DTOs/document/documentInstance/getDocumentInstanceDto';
import { DocumentInstanceQueryParameters } from 'src/DTOs/document/documentInstance/queryParameters/documentInstanceQueryParameters';
import { BillOfLadingTemplateDataDto } from 'src/models/documents/billOfLading/billOfLadingTemplateDataDto';
import { AppFile } from 'src/models/global/appFile';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { OrderService } from 'src/services/components/orders/order.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { DocumentViewerComponent } from '../document-viewer/document-viewer.component';
import { TableColumnDef } from '../types/table.types';
import { BolGeneratorComponent } from '../../documents/template-generators/bol-generator/bol-generator.component';
import { InvoiceGeneratorComponent } from '../../documents/template-generators/invoice-generator/invoice-generator.component';
import { PassingGeneratorComponent } from '../../documents/template-generators/passing-generator/passing-generator.component';
import { EntityListComponent } from '../list/entity-list/entity-list.component';
import { InvoiceTemplateDataDto } from 'src/models/documents/invoice/invoiceTemplateDataDto';
import { PassingTemplateDataDto } from 'src/models/documents/passing/passingTemplateDataDto';

//NOTE: Mos e perdor te Orders, kjo osht veq dokumente
@Component({
  selector: 'app-documents-table',
  templateUrl: './documents-table.component.html',
  styleUrls: ['./documents-table.component.css'],
  standalone: true,
  imports: [
    NgIf,
    CommonModule,
    BolGeneratorComponent,
    InvoiceGeneratorComponent,
    PassingGeneratorComponent,
    EntityListComponent
  ],
})
export class DocumentsTableComponent {
  @Input() orderId!: number;
  @Output() documentCreated = new EventEmitter<void>();

  /** Active generator:
   *   null | 'bol' | 'invoice' | 'passing' etc
   */
  mode:
    'bol' |
    'invoice' |
    'passing' |
    'shipperConfirmation' |
    'truckManifest' |
    'buyerConfirmation' |
    'deliveryConfirmation' |
    'canadianConfirmation' |
    'fileJacket' |
    null = null;

  /** Document instances list */  // LIST STATE
  allInstances: GetDocumentInstanceDto[] = [];
  instances: GetDocumentInstanceDto[] = [];
  totalCount = 0;
  loading = false;

  /** BOL Prefill */
  prefilledBol!: BillOfLadingTemplateDataDto;

  prefilledInvoice!: InvoiceTemplateDataDto;

  prefilledPassing!: PassingTemplateDataDto;

  viewMode: 'table' | 'card' = 'table';

  query: DocumentInstanceQueryParameters =
    createDefaultQueryParams<DocumentInstanceQueryParameters>();

  columns: TableColumnDef[] = [
    { field: 'title', label: 'Title', sortable: true, isLink: true },
    // If you want template name later, you can map it:
    // { field: 'templateName', label: 'Template', sortable: true, accessor: (d: any) => d.documentTemplate?.name ?? '' },
    { field: 'status', label: 'Status' },
    { field: 'createdDate', label: 'Created Date', sortable: true },
    {
      field: 'actions',
      label: 'Actions',
      accessor: () => `
        <button class="table-btn view" title="View">
          <i class="fa fa-eye"></i>
        </button>
        <button class="table-btn download" title="Download">
          <i class="fa fa-download"></i>
        </button>
      `,
    },
  ];

  constructor(
    private documentInstanceService: DocumentInstanceService,
    private orderService: OrderService,
    private fileService: FileService,
    private dialog: MatDialog
  ) { }

  ngOnInit() {
    this.loadInstances();
  }

  /** Load all generated documents for this order */
  loadInstances(): void {
    this.loading = true;

    this.query.orderId = this.orderId;

    this.documentInstanceService.getPagedInstances(this.query).subscribe({
      next: (res) => {
        this.instances = res.items;
        this.totalCount = res.totalCount;
        this.loading = false;
      },
      error: () => (this.loading = false),
    });
  }

  /** --------------------------
   *   OPEN GENERATORS
   * -------------------------- */
  openBol() {
    this.orderService.getBolData(this.orderId).subscribe((data) => {
      this.prefilledBol = data;
      this.mode = 'bol';
    });
  }

  openInvoice() {
    console.log("openInvoice CALLED");
    this.orderService.getInvoiceData(this.orderId).subscribe(data => {
      console.log("invoice-data loaded", data);
      this.prefilledInvoice = data;
      this.mode = 'invoice';
    });
  }

  openPassing() {
    this.orderService.getPassingData(this.orderId).subscribe(data => {
      this.prefilledPassing = data;
      this.mode = 'passing';
    });
  }

  cancelGenerator() {
    this.mode = null;
  }

  handleGenerated() {
    this.mode = null;
    this.loadInstances();          // refresh list
    this.documentCreated.emit();   // notify parent (if needed)
  }

  /** --------------------------
   *   EVENTS FROM CHILDREN
   * -------------------------- */
  onCancelled() {
    this.mode = null;
  }

  onGenerated() {
    this.mode = null;
    this.loadInstances();
    this.documentCreated.emit();
  }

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
