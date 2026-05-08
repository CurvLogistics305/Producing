import { Injectable } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { DocumentViewerComponent } from 'src/app/components/shared/document-viewer/document-viewer.component';
import { DocumentsModalComponent } from 'src/app/components/shared/documents-modal/documents-modal.component';
import { DeleteConfirmationComponent } from 'src/utilities/modals/generic/delete-confirmation/delete-confirmation.component';

@Injectable({
  providedIn: 'root',
})
export class DocumentsDialogService {
  constructor(private dialog: MatDialog) {}

  // Open document viewer modal
  openDocumentViewer(fileUrl: string, contentType: string) {
    return this.dialog.open(DocumentViewerComponent, {
      data: { fileUrl, contentType },
      width: '80%',
      height: '80%',
    });
  }

  // Open delete confirmation modal
  openDeleteConfirmation() {
    return this.dialog.open(DeleteConfirmationComponent);
  }

  // Open document add/edit modal
  openDocumentModal() {
    return this.dialog.open(DocumentsModalComponent, {
      width: '40%',
    });
  }
}
