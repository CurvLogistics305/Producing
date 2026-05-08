import { Component, OnInit, OnDestroy } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Subscription, forkJoin } from 'rxjs';
import { map, filter } from 'rxjs/operators';
import { CreateDocumentDto } from 'src/DTOs/document/createDocumentDto';
import { CreateDocTypeDto } from 'src/DTOs/document/docType/createDocTypeDto';
import { GetDocTypeDto } from 'src/DTOs/document/docType/getDocTypeDto';
import { AppFile } from 'src/models/global/appFile';
import { User } from 'src/models/global/user';
import { DocTypeService } from 'src/services/components/documents/doc-type.service';
import { DocumentService } from 'src/services/components/documents/document.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { UserService } from 'src/services/shared/user.service';
import { DocumentViewerComponent } from '../shared/document-viewer/document-viewer.component';
import { DeleteConfirmationComponent } from 'src/utilities/modals/generic/delete-confirmation/delete-confirmation.component';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ShipmentsWidgetComponent } from './widgets/shipments-widget/shipments-widget.component';
import { LatestOrdersComponent } from './widgets/latest-orders/latest-orders.component';
import { WeatherWidgetComponent } from '../shared/weather-widget/weather-widget.component';

@Component({
  selector: 'app-content-area',
  templateUrl: './content-area.component.html',
  styleUrls: ['./content-area.component.css'],
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    // ShipmentsWidgetComponent,
    LatestOrdersComponent,
    WeatherWidgetComponent,
    WeatherWidgetComponent,
  ],
})
export class ContentAreaComponent implements OnInit, OnDestroy {
  documentTitle: string = '';
  docType: CreateDocTypeDto = { type: '', description: '' };
  uploadedFiles: AppFile[] = [];
  fileIds: string[] = [];
  documents: Array<{
    id: number;
    title: string;
    userId: string;
    files: AppFile[];
  }> = [];
  isLoading: boolean = true;
  currentUserId: string | null = null; // Store the current user ID
  private subscriptions = new Subscription();

  constructor(
    private fileService: FileService,
    private documentService: DocumentService,
    private docTypeService: DocTypeService,
    private userService: UserService,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void {
    // Subscribe to current user and load documents once user is available
    this.subscriptions.add(
      this.userService.currentUser$
        .pipe(filter((user): user is User => user !== null)) // Ensure only valid user objects are processed
        .subscribe((user) => {
          this.currentUserId = user.userId;
          this.loadDocuments(); // Load documents only after user is available
        })
    );
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe(); // Clean up subscriptions
  }

  loadDocuments(): void {
    if (!this.currentUserId) {
      console.error('Current user ID is null');
      return;
    }

    this.isLoading = true; // Show loading indicator
    //this.documentService.getAllDocuments().subscribe(
    this.documentService.getDocumentsByUserId(this.currentUserId).subscribe(
      (docs) => {
        this.documents = docs.map((doc) => ({
          id: doc.documentId,
          title: doc.title,
          userId: doc.createdById,
          files: [],
        }));
        this.loadFilesForDocuments(); // Load files for all documents
      },
      (error) => this.handleError(error, 'Error loading documents')
    );
  }

  loadFilesForDocuments(): void {
    if (this.documents.length === 0) {
      this.isLoading = false; // No documents to load
      return;
    }

    const requests = this.documents.map((doc) =>
      this.fileService.getFilesByDocumentId(doc.id).pipe(
        map((files) => {
          doc.files = files; // Assign files to the document
        })
      )
    );

    forkJoin(requests).subscribe(
      () => {
        this.isLoading = false; // All files loaded
      },
      (error) => this.handleError(error, 'Error loading files for documents')
    );
  }

  onFileSelected(event: Event, documentId?: number): void {
    if (!this.currentUserId) {
      console.error('User ID is not available');
      return;
    }

    const input = event.target as HTMLInputElement;
    const files = input?.files;

    if (files) {
      Array.from(files).forEach((file) => {
        this.fileService
          .uploadFile(file, 'Document', this.currentUserId!, documentId)
          .subscribe(
            (uploadedFile) => {
              this.uploadedFiles.push(uploadedFile);
              this.fileIds.push(uploadedFile.fileId);
            },
            (error) => this.handleError(error, 'Error uploading file')
          );
      });
    }
  }

  confirmDeletion(file: AppFile): void {
    if (!file.fileId) {
      console.error('Invalid file data:', file);
      return;
    }

    const dialogRef = this.dialog.open(DeleteConfirmationComponent);

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        // User confirmed deletion
        this.removeFile(file);
      }
    });
  }

  removeFile(file: AppFile): void {
    if (!file.fileId) {
      console.error('Invalid file data:', file);
      return;
    }

    this.fileService.deleteFile(file.fileId).subscribe(
      () => {
        console.log(`File ${file.fileId} successfully deleted`);
        this.documents = this.documents.map((doc) => ({
          ...doc,
          files: doc.files.filter((f) => f.fileId !== file.fileId),
        }));
      },
      (error) => this.handleError(error, 'Error removing file')
    );
  }

  onSubmit(): void {
    // if (!this.currentUserId) {
    //   console.error('User ID is not available');
    //   return;
    // }

    // this.docTypeService.createDocType(this.docType).subscribe(
    //   (docType: GetDocTypeDto) => {
    //     const documentDto: CreateDocumentDto = {
    //       title: this.documentTitle,
    //       docTypeId: docType.docTypeId,
    //       createdById: this.currentUserId!,
    //       fileIds: this.fileIds,
    //     };

    //     this.documentService.createDocument(documentDto).subscribe(
    //       (documentId) => {
    //         this.uploadedFiles.forEach((file) => {
    //           if (!file.documentId) {
    //             this.fileService
    //               .editFile(
    //                 file.fileId,
    //                 null,
    //                 'Document',
    //                 this.currentUserId!,
    //                 documentId
    //               )
    //               .subscribe(
    //                 () =>
    //                   console.log(
    //                     `File ${file.fileId} updated with documentId ${documentId}`
    //                   ),
    //                 (error) =>
    //                   this.handleError(
    //                     error,
    //                     'Error updating file with documentId'
    //                   )
    //               );
    //           }
    //         });
    //         this.loadDocuments(); // Reload documents after submission
    //       },
    //       (error) => this.handleError(error, 'Error creating document')
    //     );
    //   },
    //   (error) => this.handleError(error, 'Error creating doc type')
    // );
  }

  openViewer(file: AppFile): void {
    if (!file.filePath || !file.contentType) {
      console.error('Invalid file data for viewer:', file);
      return;
    }

    const fileUrl = this.fileService.constructFileUrl(file.filePath);
    const contentType = file.contentType;

    console.log('Opening Viewer - File URL:', fileUrl); // Log fileUrl
    console.log('Opening Viewer - Content Type:', contentType); // Log contentType

    this.dialog.open(DocumentViewerComponent, {
      data: { fileUrl, contentType },
      width: '80%',
      height: '80%',
    });
  }

  handleError(error: any, message: string): void {
    console.error(message, error);
    this.isLoading = false; // Ensure loading stops on error
  }
}
