import { CommonModule } from '@angular/common';
import { HttpEventType } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { filter, firstValueFrom, take } from 'rxjs';
import { CreateDocumentDto } from 'src/DTOs/document/createDocumentDto';
import { User } from 'src/models/global/user';
import { DocumentService } from 'src/services/components/documents/document.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { UserService } from 'src/services/shared/user.service';
import { DocTypeSelectorComponent } from '../doc-type-selector/doc-type-selector.component';

@Component({
  selector: 'app-create-document',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    DocTypeSelectorComponent
  ],
  templateUrl: './create-document.component.html',
  styleUrl: './create-document.component.css'
})
export class CreateDocumentComponent {
  title = '';
  selectedDocTypeId: number | null = null;
  selectedFiles: File[] = [];

  isSubmitting = false;
  isProcessing = false;
  processingMessage = '';
  uploadProgress = 0;

  constructor(
    private documentService: DocumentService,
    private fileService: FileService,
    private userService: UserService,
    private router: Router,
    private toastr: ToastrService
  ) { }

  onDocTypeSelected(docTypeId: number | null) {
    this.selectedDocTypeId = docTypeId;
  }

  validate(): string[] {
    const errors: string[] = [];

    if (!this.title.trim()) {
      errors.push('Title is required');
    }

    if (!this.selectedDocTypeId) {
      errors.push('Document type is required');
    }

    return errors;
  }

  onFilesSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    if (!input.files) return;

    const files = Array.from(input.files);

    files.forEach(file => {
      const exists = this.selectedFiles.some(
        existing => existing.name === file.name && existing.size === file.size
      );

      if (!exists) {
        this.selectedFiles.push(file);
      }
    });

    input.value = '';
  }

  removeFile(index: number) {
    this.selectedFiles.splice(index, 1);
  }

  async onSubmit() {
    if (this.isSubmitting) return;

    const errors = this.validate();
    if (errors.length) {
      this.toastr.error(errors.join('\n'), 'Validation Error');
      return;
    }

    const userId = await this.resolveCurrentUserId();
    if (!userId) {
      this.toastr.error('Current user is not available yet. Please try again.');
      return;
    }

    this.isSubmitting = true;

    const dto: CreateDocumentDto = {
      title: this.title.trim(),
      docTypeId: this.selectedDocTypeId!,
      createdById: userId
    };

    this.documentService.createDocument(dto).subscribe({
      next: createdDocument => {
        if (!this.selectedFiles.length) {
          this.finishSuccess();
          return;
        }

        this.isProcessing = true;
        this.processingMessage = 'Uploading attachments...';
        this.uploadProgress = 0;

        const totalFiles = this.selectedFiles.length;
        let completedFiles = 0;
        let failed = false;

        this.selectedFiles.forEach(file => {
          this.fileService
            .uploadFileWithProgress(file, 'Document', userId, createdDocument.documentId)
            .subscribe({
              next: event => {
                if (event.type === HttpEventType.UploadProgress && event.total) {
                  const fileProgress = event.loaded / event.total;
                  this.uploadProgress = Math.round(
                    ((completedFiles + fileProgress) / totalFiles) * 100
                  );
                }

                if (event.type === HttpEventType.Response) {
                  completedFiles += 1;
                  this.uploadProgress = Math.round((completedFiles / totalFiles) * 100);

                  if (completedFiles === totalFiles) {
                    this.processingMessage = 'Finalizing...';

                    if (failed) {
                      this.toastr.warning('Document created, but some attachments failed to upload.');
                    }

                    this.finishSuccess();
                  }
                }
              },
              error: () => {
                failed = true;
                completedFiles += 1;
                this.uploadProgress = Math.round((completedFiles / totalFiles) * 100);

                if (completedFiles === totalFiles) {
                  this.toastr.warning('Document created, but some attachments failed to upload.');
                  this.finishSuccess();
                }
              }
            });
        });
      },
      error: () => {
        this.toastr.error('Failed to create document');
        this.isSubmitting = false;
        this.isProcessing = false;
      }
    });
  }

  backToDocuments() {
    this.router.navigate(['/documents']);
  }

  trackFile(_index: number, file: File): string {
    return `${file.name}-${file.size}`;
  }

  private async resolveCurrentUserId(): Promise<string | null> {
    if (this.userService.currentUserValue?.userId) {
      return this.userService.currentUserValue.userId;
    }

    const user = await firstValueFrom(
      this.userService.currentUser$.pipe(
        filter((value): value is User => !!value?.userId),
        take(1)
      )
    ).catch(() => null);

    return user?.userId ?? null;
  }

  private finishSuccess() {
    this.isProcessing = false;
    this.isSubmitting = false;
    this.uploadProgress = 0;

    this.toastr.success('Document created successfully');
    this.documentService.invalidateCache();
    this.router.navigate(['/documents']);
  }
}
