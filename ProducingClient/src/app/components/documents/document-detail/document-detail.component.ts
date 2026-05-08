import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { filter, firstValueFrom, forkJoin, take } from 'rxjs';
import { GetDocTypeDto } from 'src/DTOs/document/docType/getDocTypeDto';
import { GetDocumentDto } from 'src/DTOs/document/getDocumentDto';
import { UpdateDocumentDto } from 'src/DTOs/document/updateDocumentDto';
import { AppFile } from 'src/models/global/appFile';
import { User } from 'src/models/global/user';
import { DocTypeService } from 'src/services/components/documents/doc-type.service';
import { DocumentService } from 'src/services/components/documents/document.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { UserService } from 'src/services/shared/user.service';
import { DocumentViewerComponent } from '../../shared/document-viewer/document-viewer.component';

@Component({
  selector: 'app-document-detail',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './document-detail.component.html',
  styleUrl: './document-detail.component.css'
})
export class DocumentDetailComponent implements OnInit {
  document: GetDocumentDto | null = null;
  files: AppFile[] = [];
  docTypes: GetDocTypeDto[] = [];

  loading = true;
  saving = false;
  loadingDocTypes = false;

  isEditing = false;
  editTitle = '';
  editDocTypeId: number | null = null;

  newFiles: File[] = [];
  removedFileIds = new Set<string>();

  sections = {
    overview: true,
    attachments: true,
    audit: true
  };

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private documentService: DocumentService,
    private fileService: FileService,
    private docTypeService: DocTypeService,
    private userService: UserService,
    private dialog: MatDialog,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    void this.loadDocument();
  }

  get documentId(): number {
    return Number(this.route.snapshot.paramMap.get('documentId'));
  }

  get isEditRoute(): boolean {
    return this.route.snapshot.routeConfig?.path?.startsWith('edit/') ?? false;
  }

  get authorName(): string {
    return this.fullUserName(this.document?.createdBy);
  }

  get updatedByName(): string {
    return this.fullUserName(this.document?.updatedBy);
  }

  get activeFiles(): AppFile[] {
    return this.files.filter(file => !this.removedFileIds.has(file.fileId));
  }

  async startEdit(): Promise<void> {
    if (!this.document) return;

    await this.ensureDocTypesLoaded();
    this.editTitle = this.document.title;
    this.editDocTypeId = this.document.docTypeId;
    this.newFiles = [];
    this.removedFileIds.clear();
    this.isEditing = true;
  }

  cancelEdit(): void {
    if (this.isEditRoute && this.document) {
      void this.router.navigate(['/documents/view', this.document.documentId]);
      return;
    }

    this.isEditing = false;
    this.editTitle = this.document?.title ?? '';
    this.editDocTypeId = this.document?.docTypeId ?? null;
    this.newFiles = [];
    this.removedFileIds.clear();
  }

  async saveEdit(): Promise<void> {
    if (!this.document || this.saving) return;

    if (!this.editTitle.trim()) {
      this.toastr.warning('Title is required');
      return;
    }

    if (!this.editDocTypeId) {
      this.toastr.warning('Document type is required');
      return;
    }

    const userId = await this.resolveCurrentUserId();
    if (!userId) {
      this.toastr.error('Current user is not available yet. Please try again.');
      return;
    }

    this.saving = true;

    try {
      const uploadedFiles = this.newFiles.length
        ? await firstValueFrom(
          forkJoin(
            this.newFiles.map(file =>
              this.fileService.uploadFile(file, 'Document', userId, this.document!.documentId)
            )
          )
        )
        : [];

      const fileIds = [
        ...this.activeFiles.map(file => file.fileId),
        ...uploadedFiles.map(file => file.fileId)
      ];

      const dto: UpdateDocumentDto = {
        title: this.editTitle.trim(),
        docTypeId: this.editDocTypeId,
        fileIds,
        createdById: this.document.createdById,
        updatedById: userId,
        createdDate: this.document.createdDate
      };

      await firstValueFrom(this.documentService.updateDocument(this.document.documentId, dto));

      this.document.title = dto.title;
      this.document.docTypeId = dto.docTypeId;
      this.document.docType = this.docTypes.find(type => type.docTypeId === dto.docTypeId);
      this.document.fileIds = fileIds;
      this.document.fileCount = fileIds.length;
      this.document.updatedById = userId;

      this.files = [...this.activeFiles, ...uploadedFiles];

      this.documentService.invalidateCache();
      this.isEditing = false;
      this.newFiles = [];
      this.removedFileIds.clear();
      this.toastr.success('Document updated');
      await this.router.navigate(['/documents/view', this.document.documentId]);
    } catch {
      this.toastr.error('Failed to update document');
    } finally {
      this.saving = false;
    }
  }

  onFilesSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files) return;

    const incomingFiles = Array.from(input.files);

    incomingFiles.forEach(file => {
      const exists = this.newFiles.some(
        existing => existing.name === file.name && existing.size === file.size
      );

      if (!exists) {
        this.newFiles.push(file);
      }
    });

    input.value = '';
  }

  removeExistingFile(fileId: string): void {
    this.removedFileIds.add(fileId);
  }

  restoreExistingFile(fileId: string): void {
    this.removedFileIds.delete(fileId);
  }

  removeNewFile(index: number): void {
    this.newFiles.splice(index, 1);
  }

  openFile(file: AppFile): void {
    const fileUrl = this.fileService.constructFileUrl(file.filePath);
    this.dialog.open(DocumentViewerComponent, {
      data: { fileUrl, contentType: file.contentType },
      width: '80%',
      height: '80%'
    });
  }

  downloadFile(file: AppFile): void {
    this.fileService.downloadFile(file.fileId).subscribe(blob => {
      const url = window.URL.createObjectURL(blob);
      const link = window.document.createElement('a');
      link.href = url;
      link.download = file.fileName;
      link.click();
      window.URL.revokeObjectURL(url);
    });
  }

  formatFileSize(bytes: number): string {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
  }

  fileIcon(contentType: string): string {
    if (contentType.includes('pdf')) return 'fa-file-pdf';
    if (contentType.includes('image')) return 'fa-file-image';
    if (contentType.includes('word') || contentType.includes('document')) return 'fa-file-word';
    if (contentType.includes('excel') || contentType.includes('sheet')) return 'fa-file-excel';
    if (contentType.includes('zip') || contentType.includes('compressed')) return 'fa-file-zipper';
    return 'fa-file-lines';
  }

  toggleSection(section: 'overview' | 'attachments' | 'audit'): void {
    this.sections[section] = !this.sections[section];
  }

  backToDocuments(): void {
    this.router.navigate(['/documents']);
  }

  trackFile(_index: number, file: AppFile): string {
    return file.fileId;
  }

  trackPendingFile(_index: number, file: File): string {
    return `${file.name}-${file.size}`;
  }

  private async loadDocument(showLoader = true): Promise<void> {
    if (showLoader) {
      this.loading = true;
    }

    try {
      const { document, files } = await firstValueFrom(
        forkJoin({
          document: this.documentService.getDocumentById(this.documentId),
          files: this.fileService.getFilesByDocumentId(this.documentId)
        })
      );

      this.document = document;
      this.files = files;

      if (this.isEditRoute) {
        await this.startEdit();
      }
    } catch {
      this.toastr.error('Failed to load document');
    } finally {
      this.loading = false;
    }
  }

  private async ensureDocTypesLoaded(): Promise<void> {
    if (this.docTypes.length || this.loadingDocTypes) return;

    this.loadingDocTypes = true;

    try {
      this.docTypes = await firstValueFrom(this.docTypeService.getAllDocTypes());
    } catch {
      this.toastr.error('Failed to load document types');
    } finally {
      this.loadingDocTypes = false;
    }
  }

  private fullUserName(user?: { firstName?: string; lastName?: string } | null): string {
    const fullName = [user?.firstName, user?.lastName]
      .filter(part => !!part?.trim())
      .join(' ');

    return fullName || 'N/A';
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
}
