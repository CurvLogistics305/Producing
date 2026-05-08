import { CommonModule, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { EntityListComponent } from 'src/app/components/shared/list/entity-list/entity-list.component';
import { DeleteConfirmationComponent } from 'src/app/components/shared/modals/delete-confirmation/delete-confirmation.component';
import { DocumentMode } from 'src/app/components/shared/types/document-mode.type';
import { EntityActionsConfig } from 'src/app/components/shared/types/entity-actions-config.types';
import { TableColumnDef } from 'src/app/components/shared/types/table.types';
import { GetDocumentInstanceDto } from 'src/DTOs/document/documentInstance/getDocumentInstanceDto';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { DocumentEmailModalComponent } from '../document-email-modal/document-email-modal.component';

@Component({
  selector: 'app-documents-panel',
  standalone: true,
  imports: [
    NgIf,
    CommonModule,
    FormsModule,
    EntityListComponent
  ],
  templateUrl: './documents-panel.component.html',
  styleUrl: './documents-panel.component.css'
})
export class DocumentsPanelComponent {
  constructor(
    private dialog: MatDialog,
    private toastr: ToastrService,
    private documentInstanceService: DocumentInstanceService
  ) {}

  @Input() orderId!: number;
  @Input() columns: TableColumnDef[] = [];
  @Input() instances: GetDocumentInstanceDto[] = [];
  @Input() totalCount = 0;
  @Input() pageIndex = 0;
  @Input() pageSize = 10;
  @Input() loading = false;
  @Input() viewMode: 'table' | 'card' = 'table';

  @Output() search = new EventEmitter<string>();
  @Output() sort = new EventEmitter<{ field: string; direction: 'asc' | 'desc' }>();
  @Output() page = new EventEmitter<{ pageNumber: number; pageSize: number }>();
  @Output() view = new EventEmitter<GetDocumentInstanceDto>();
  @Output() delete = new EventEmitter<GetDocumentInstanceDto>();
  @Output() print = new EventEmitter<GetDocumentInstanceDto>();
  @Output() openGenerator = new EventEmitter<DocumentMode>();

  editingInstance: GetDocumentInstanceDto | null = null;
  editingTitle = '';
  isRenaming = false;

  documentsActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: true,
    builder: false,
    print: false,
    email: true
  };

  onSearch(term: string) {
    this.search.emit(term);
  }

  onSort(event: { field: string; direction: 'asc' | 'desc' }) {
    this.sort.emit(event);
  }

  onPage(event: { pageNumber: number; pageSize: number }) {
    this.page.emit(event);
  }

  onView(instance: GetDocumentInstanceDto) {
    this.view.emit(instance);
  }

  onDelete(instance: GetDocumentInstanceDto) {
    const ref = this.dialog.open(DeleteConfirmationComponent, {
      data: {
        entityType: 'Document',
        entityName: instance.title ?? `#${instance.documentInstanceId}`
      },
      panelClass: 'rounded-dialog'
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;
      this.delete.emit(instance);
    });
  }

  onPrint(instance: GetDocumentInstanceDto) {
    this.print.emit(instance);
  }

  onEmail(instance: GetDocumentInstanceDto): void {
    const ref = this.dialog.open(DocumentEmailModalComponent, {
      data: {
        documentInstanceId: instance.documentInstanceId,
        documentTitle: instance.title,
        orderId: this.orderId
      },
      minWidth: '480px',
      maxWidth: '90vw',
      disableClose: false
    });

    ref.afterClosed().subscribe(sent => {
      if (sent) this.toastr.success('Document sent successfully.');
    });
  }

  onRename(instance: GetDocumentInstanceDto): void {
    this.editingInstance = instance;
    this.editingTitle = instance.title;
  }

  cancelRename(): void {
    this.editingInstance = null;
    this.editingTitle = '';
  }

  saveRename(): void {
    const instance = this.editingInstance!;
    const newTitle = this.editingTitle.trim();
    if (!newTitle) return;
    this.isRenaming = true;
    this.documentInstanceService.update(instance.documentInstanceId, { title: newTitle }).subscribe({
      next: () => {
        instance.title = newTitle;
        this.instances = [...this.instances];
        this.isRenaming = false;
        this.editingInstance = null;
        this.editingTitle = '';
        this.toastr.success('Document renamed.');
      },
      error: () => {
        this.isRenaming = false;
        this.toastr.error('Failed to rename document.');
      }
    });
  }

  triggerCreate(mode: DocumentMode) {
    this.openGenerator.emit(mode);
  }
}
