import { Injectable } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { DocumentViewerComponent } from '../../../app/components/shared/document-viewer/document-viewer.component';
import { AppFile } from 'src/models/global/appFile';
import { DeleteConfirmationComponent } from 'src/utilities/modals/generic/delete-confirmation/delete-confirmation.component';
import { DocumentsModalComponent } from '../../../app/components/shared/documents-modal/documents-modal.component';

@Injectable({
  providedIn: 'root',
})
export class DocumentTableViewerService {
  constructor(private dialog: MatDialog, private fileService: FileService) {}

  // Open document viewer
  openViewer(file: AppFile): void {
    const fileUrl = this.fileService.constructFileUrl(file.filePath);
    const contentType = file.contentType;

    this.dialog.open(DocumentViewerComponent, {
      data: { fileUrl, contentType },
      width: '80%',
      height: '80%',
    });
  }
  // Confirm deletion
  confirmDeletion(file: AppFile): void {
    const dialogRef = this.dialog.open(DeleteConfirmationComponent);

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.fileService.deleteFile(file.fileId).subscribe(() => {
          console.log('File deleted:', file);
        });
      }
    });
  }
  // Open Add Document Modal
  openAddDocumentModal(): void {
    this.dialog.open(DocumentsModalComponent, {
      width: '40%',
    });
  }
}
