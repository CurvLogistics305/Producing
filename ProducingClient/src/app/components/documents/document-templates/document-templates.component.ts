import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { EntityListComponent } from '../../shared/list/entity-list/entity-list.component';
import { GetDocumentTemplateDto } from 'src/DTOs/document/documentTemplate/getDocumentTemplateDto';
import { DocumentTemplateService } from 'src/services/components/documents/document-template.service';
import { TableColumnDef } from '../../shared/types/table.types';
import { DocumentTemplateQueryParameters } from 'src/DTOs/document/documentTemplate/queryParameters/documentTemplateQueryParameters';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { InvoiceTemplateDataDto } from 'src/models/documents/invoice/invoiceTemplateDataDto';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { FormsModule } from '@angular/forms';
import { UserService } from 'src/services/shared/user.service';
import { InvoiceGeneratorComponent } from '../template-generators/invoice-generator/invoice-generator.component';
import { EntityActionsConfig } from '../../shared/types/entity-actions-config.types';

//NOTE: TO BE REMOVED AS A COMPONENT
@Component({
  selector: 'app-document-templates',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    EntityListComponent
    //,
    //InvoiceGeneratorComponent
  ],
  templateUrl: './document-templates.component.html',
  styleUrl: './document-templates.component.css'
})
export class DocumentTemplatesComponent implements OnInit {
  query = createDefaultQueryParams<DocumentTemplateQueryParameters>();
  result?: PaginatedResult<GetDocumentTemplateDto>;
  loading = false;

  templates: GetDocumentTemplateDto[] = [];

  documentActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: true,
    builder: false,
    print: false
  };

  columns: TableColumnDef[] = [
    { field: 'name', label: 'Template', isLink: true },
    { field: 'templateCode', label: 'Code' },
    { field: 'version', label: 'Version' },
    { field: 'isActive', label: 'Active', accessor: t => t.isActive ? 'Yes' : 'No' },
  ];

  constructor(private documentTemplateService: DocumentTemplateService,
    private router: Router) { }

  ngOnInit() {
    // this.documentTemplateService.getAll().subscribe(r => this.templates = r);
    this.loadTemplates();
  }

  loadTemplates() {
    this.loading = true;
    this.documentTemplateService.getPagedTemplates(this.query).subscribe({
      next: res => {
        this.result = res;
        this.templates = res.items;
        this.loading = false;
      },
      error: () => (this.loading = false),
    });
  }

  openEditor(t: GetDocumentTemplateDto) {
    this.router.navigate(['/documents/editor', t.documentTemplateId]);
  }

  onCreateClicked(): void {
    this.router.navigate(['/documents/templates/create']);
  }

  //TBD
  // onDeleteCustomer(customerId: number): void {
  //   if (!confirm('Are you sure you want to delete this customer?')) return;

  //   this.customerService.delete(customerId).subscribe(() => {
  //     this.query$.next({ ...this.query$.value }); // refresh
  //   });
  // }

  // submitInvoice() {
  //   const dto = {
  //     documentTemplateId: 1,
  //     title: `Invoice ${this.model.invoiceNumber}`,
  //     dataJson: JSON.stringify(this.model),
  //     userId: this.userService.currentUserValue?.userId!
  //   };

  //   console.log('Submitting DTO:', dto);
  //   this.documentInstanceService.create(dto).subscribe({
  //     next: () => this.router.navigate(['/documents/instances']),
  //     error: err => console.error('PDF generation failed', err),
  //   });
  // }
}

// submitInvoice() {
//   const total = this.model.items.reduce((sum, item) => sum + item.quantity * item.unitPrice, 0);
//   this.model.totalAmount = total;

//   const dto = {
//     documentTemplateId: 1, // Adjust or make dynamic later
//     title: `Invoice ${this.model.invoiceNumber}`,
//     dataJson: JSON.stringify(this.model),
//     userId: 'system'
//   };

//   this.documentInstanceService.create(dto).subscribe({
//     next: () => {
//       this.showGenerateForm = false;
//       this.router.navigate(['/documents/instances']);
//     },
//     error: (err) => console.error('PDF generation failed', err),
//   });
// }

//TEST
// generateInvoice() {
//   const dto: InvoiceTemplateDataDto = {
//     invoiceNumber: 'INV-2025-0001',
//     customerName: 'Tropical Sales of Florida LLC',
//     customerAddress: '1305 W Martin Luther King Jr Blvd, FL 33563',
//     shipDate: '2025-05-25',
//     items: [
//       { quantity: 150, description: 'Ginger F.O.B.', unitPrice: 2.0 },
//       { quantity: 50, description: 'Turmeric F.O.B.', unitPrice: 3.5 },
//     ],
//     totalAmount: 150 * 2 + 50 * 3.5,
//   };

//   this.documentTemplateService.generateInvoice(dto).subscribe({
//     next: (pdfBlob) => {
//       const url = window.URL.createObjectURL(pdfBlob);
//       window.open(url, '_blank');
//     },
//     error: (err) => console.error('PDF generation failed', err),
//   });
// }