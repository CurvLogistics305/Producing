import { Component, Input } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { DocumentViewerComponent } from '../document-viewer/document-viewer.component';
import { AppFile } from 'src/models/global/appFile';

@Component({
  standalone: true,
  selector: 'app-file-attachment',
  templateUrl: './file-attachment.component.html',
  styleUrls: ['./file-attachment.component.css'],
})
export class FileAttachmentComponent {
  @Input() file!: AppFile;

  constructor(private fileService: FileService, private dialog: MatDialog) {}

  viewFile() {
    const fileUrl = this.fileService.constructFileUrl(this.file.filePath);
    this.dialog.open(DocumentViewerComponent, {
      data: { fileUrl, contentType: this.file.contentType },
      width: '80%',
      height: '80%',
    });
  }

  downloadFile() {
    const fileUrl = this.fileService.constructFileUrl(this.file.filePath);
    const link = document.createElement('a');
    link.href = fileUrl;
    link.download = this.file.fileName;
    link.click();
  }
}
