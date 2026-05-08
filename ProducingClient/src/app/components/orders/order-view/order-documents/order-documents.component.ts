import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { catchError, of, switchMap } from 'rxjs';
import { DocumentViewerComponent } from 'src/app/components/shared/document-viewer/document-viewer.component';
import { DocumentMode } from 'src/app/components/shared/types/document-mode.type';
import { TableColumnDef } from 'src/app/components/shared/types/table.types';
import { GetDocumentInstanceDto } from 'src/DTOs/document/documentInstance/getDocumentInstanceDto';
import { DocumentInstanceQueryParameters } from 'src/DTOs/document/documentInstance/queryParameters/documentInstanceQueryParameters';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { OrderService } from 'src/services/components/orders/order.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { DocumentEditorPaneComponent } from './document-editor-pane/document-editor-pane.component';
import { DocumentsPanelComponent } from './documents-panel/documents-panel.component';
import { ShipperConfirmationTemplateDataDto } from 'src/models/documents/shipperConfirmation/shipperConfirmationTemplateDataDto';

@Component({
  selector: 'app-order-documents',
  standalone: true,
  imports: [
    CommonModule,
    DocumentsPanelComponent,
    DocumentEditorPaneComponent
  ],
  templateUrl: './order-documents.component.html',
  styleUrl: './order-documents.component.css',
})
export class OrderDocumentsComponent implements OnInit {
  @Input() orderId!: number;
  @Output() documentCreated = new EventEmitter<void>();

  /** Which generator is open on the right */
  mode: DocumentMode | null = null;

  /** List state */
  instances: GetDocumentInstanceDto[] = [];
  totalCount = 0;
  loading = false;
  viewMode: 'table' | 'card' = 'table';

  query: DocumentInstanceQueryParameters = {
    pageNumber: 1,
    pageSize: 10,
    sortBy: 'createdDate',
    sortDirection: 'desc',
    searchTerm: '',
    orderId: 0,
  };

  /** Table definition for the left panel */
  columns: TableColumnDef[] = [
    { field: 'title', label: 'Title', sortable: true, isLink: true },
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

  // Prefill models for each generator
  prefilledBol: any;
  prefilledInvoice: any;
  prefilledPassing: any;
  // prefilledShipperConfirmation: any;
  prefilledShipperConfirmation: ShipperConfirmationTemplateDataDto[] = [];
  prefilledTruckManifest: any;
  prefilledBuyerConfirmation: any;
  prefilledDeliveryConfirmation: any;
  prefilledCanadianConfirmation: any;
  prefilledFileJacket: any;

  constructor(
    private documentInstanceService: DocumentInstanceService,
    private orderService: OrderService,
    private fileService: FileService,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void {
    this.loadInstances();
  }

  /** ---------------------------
   *  DATA LOADING
   * --------------------------- */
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

  refreshDocuments(): void {
    this.loading = true;
    this.documentInstanceService.invalidateCache();
    this.loadInstances();
  }

  /** ---------------------------
   *  LEFT PANEL EVENTS
   * --------------------------- */
  onSearch(term: string): void {
    this.query.searchTerm = term;
    this.query.pageNumber = 1;
    this.loadInstances();
  }

  onSortChanged(event: { field: string; direction: 'asc' | 'desc' }): void {
    this.query.sortBy = event.field;
    this.query.sortDirection = event.direction;
    this.loadInstances();
  }

  onPageChanged(event: { pageNumber: number; pageSize: number }): void {
    this.query.pageNumber = event.pageNumber;
    this.query.pageSize = event.pageSize;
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

  onDeleteClicked(instance: GetDocumentInstanceDto): void {
    this.documentInstanceService.delete(instance.documentInstanceId).pipe(
      switchMap(() => {
        if (!instance.fileId) {
          return of(void 0);
        }

        return this.fileService.deleteFile(instance.fileId).pipe(
          catchError((err) => {
            console.error('Document instance deleted, but file deletion failed.', err);
            return of(void 0);
          })
        );
      })
    ).subscribe({
      next: () => {
        this.documentInstanceService.invalidateCache();
        this.loadInstances();
      },
      error: (err) => {
        console.error('Failed to delete document instance.', err);
      }
    });
  }

  /** ---------------------------
   *  OPEN GENERATORS (from buttons)
   * --------------------------- */
  openGenerator(mode: DocumentMode): void {
    // Central place where we prefetch data if needed
    switch (mode) {
      case 'bol':
        this.orderService.getBolData(this.orderId).subscribe((data) => {
          this.prefilledBol = data;
          this.mode = 'bol';
        });
        break;

      case 'invoice':
        this.orderService.getInvoiceData(this.orderId).subscribe((data) => {
          this.prefilledInvoice = data;
          this.mode = 'invoice';
        });
        break;

      case 'passing':
        this.orderService.getPassingData(this.orderId).subscribe((data) => {
          this.prefilledPassing = data;
          this.mode = 'passing';
        });
        break;

      case 'shipperConfirmation':
        // this.orderService
        //   .getShipperConfirmationData(this.orderId)
        //   .subscribe((data) => {
        //     this.prefilledShipperConfirmation = data;
        //     this.mode = 'shipperConfirmation';
        //   });

        this.orderService.getShipperConfirmationData(this.orderId)
          .subscribe(data => {
            this.prefilledShipperConfirmation = data;
            this.mode = 'shipperConfirmation';
          });
        break;

      case 'truckManifest':
        this.orderService
          .getTruckManifestData(this.orderId)
          .subscribe((data) => {
            this.prefilledTruckManifest = data;
            this.mode = 'truckManifest';
          });
        break;

      case 'buyerConfirmation':
        this.orderService
          .getBuyerConfirmationData(this.orderId)
          .subscribe((data) => {
            this.prefilledBuyerConfirmation = data;
            this.mode = 'buyerConfirmation';
          });
        break;

      case 'deliveryConfirmation':
        this.orderService
          .getDeliveryConfirmationData(this.orderId)
          .subscribe((data) => {
            this.prefilledDeliveryConfirmation = data;
            this.mode = 'deliveryConfirmation';
          });
        break;

      case 'canadianConfirmation':
        this.orderService
          .getCanadianConfirmationData(this.orderId)
          .subscribe((data) => {
            this.prefilledCanadianConfirmation = data;
            this.mode = 'canadianConfirmation';
          });
        break;

      case 'fileJacket':
        this.orderService.getFileJacketData(this.orderId).subscribe((data) => {
          this.prefilledFileJacket = data;
          this.mode = 'fileJacket';
        });
        break;
    }
  }

  /** ---------------------------
   *  RIGHT PANE EVENTS
   * --------------------------- */
  onCancelGenerator(): void {
    this.mode = null;
  }

  onHandleGenerated(): void {
    this.mode = null;
    this.loadInstances();
    this.documentCreated.emit();
  }

  /** Helper: get current prefill model for the editor pane */
  get activePrefill(): any {
    switch (this.mode) {
      case 'bol':
        return this.prefilledBol;
      case 'invoice':
        return this.prefilledInvoice;
      case 'passing':
        return this.prefilledPassing;
      case 'shipperConfirmation':
        return this.prefilledShipperConfirmation;
      case 'truckManifest':
        return this.prefilledTruckManifest;
      case 'buyerConfirmation':
        return this.prefilledBuyerConfirmation;
      case 'deliveryConfirmation':
        return this.prefilledDeliveryConfirmation;
      case 'canadianConfirmation':
        return this.prefilledCanadianConfirmation;
      case 'fileJacket':
        return this.prefilledFileJacket;
      default:
        return null;
    }
  }
}
