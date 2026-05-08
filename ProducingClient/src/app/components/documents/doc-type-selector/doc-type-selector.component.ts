import { NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { GetDocTypeDto } from 'src/DTOs/document/docType/getDocTypeDto';
import { DocTypeService } from 'src/services/components/documents/doc-type.service';
import { DocTypeCreatorComponent } from './doc-type-creator/doc-type-creator.component';
import { UpdateDocTypeDto } from 'src/DTOs/document/docType/updateDocTypeDto';

@Component({
  selector: 'app-doc-type-selector',
  standalone: true,
  imports: [
    FormsModule,
    NgIf,
    NgFor,
    DocTypeCreatorComponent
  ],
  templateUrl: './doc-type-selector.component.html',
  styleUrl: './doc-type-selector.component.css'
})
export class DocTypeSelectorComponent implements OnInit {
  @Output() docTypeSelected = new EventEmitter<number | null>();

  docTypes: GetDocTypeDto[] = [];
  selectedDocTypeId: number | null = null;
  creatingNewDocType: boolean = false;

  searchTerm = '';
  filteredDocTypes: GetDocTypeDto[] = [];
  dropdownOpen = false;

  selectedDocType: GetDocTypeDto | null = null;

  isEditing = false;

  editDocType: UpdateDocTypeDto = {
    type: '',
    description: ''
  };

  constructor(
    private docTypeService: DocTypeService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadDocTypes();
  }

  loadDocTypes(): void {
    this.docTypeService.getAllDocTypes().subscribe({
      next: (data) => {
        this.docTypes = data;
        this.filteredDocTypes = data;
      },
      error: () => this.toastr.error('Failed to load document types.')
    });
  }

  onDocTypeChange(): void {
    if (this.selectedDocTypeId) {
      this.docTypeSelected.emit(this.selectedDocTypeId);
    }
  }

  onNewDocTypeCreated(newDocType: GetDocTypeDto): void {
    this.docTypes.push(newDocType);

    this.filteredDocTypes = this.docTypes;

    this.selectedDocTypeId = newDocType.docTypeId;
    this.selectedDocType = newDocType;

    this.docTypeSelected.emit(this.selectedDocTypeId);

    this.creatingNewDocType = false;
  }

  startEdit() {
    if (!this.selectedDocType) return;

    this.isEditing = true;

    this.editDocType = {
      type: this.selectedDocType.type,
      description: this.selectedDocType.description ?? ''
    };
  }

  cancelEdit() {
    this.isEditing = false;
  }

  clearSelectedType() {
    this.selectedDocTypeId = null;
    this.selectedDocType = null;
    this.isEditing = false;
    this.searchTerm = '';
    this.filteredDocTypes = this.docTypes;
    this.docTypeSelected.emit(null);
  }

  saveEdit() {
    if (!this.selectedDocTypeId) return;

    if (!this.editDocType.type?.trim()) {
      this.toastr.warning('Type is required');
      return;
    }

    this.docTypeService
      .updateDocType(this.selectedDocTypeId, this.editDocType)
      .subscribe({
        next: () => {
          // update local list
          const existing = this.docTypes.find(d => d.docTypeId === this.selectedDocTypeId);
          if (existing) {
            existing.type = this.editDocType.type;
            existing.description = this.editDocType.description;
          }

          // update selected reference
          this.selectedDocType = existing ?? null;

          this.toastr.success('Document type updated');
          this.isEditing = false;
        },
        error: () => {
          this.toastr.error('Failed to update document type');
        }
      });
  }

  onBlur() {
    setTimeout(() => {
      this.dropdownOpen = false;
    }, 150);
  }

  filterDocTypes() {
    const term = this.searchTerm.toLowerCase();

    if (!term) {
      this.filteredDocTypes = this.docTypes;
      return;
    }

    this.filteredDocTypes = this.docTypes.filter(d =>
      d.type.toLowerCase().includes(term)
    );
  }

  selectDocType(type: GetDocTypeDto) {
    this.selectedDocTypeId = type.docTypeId;
    this.selectedDocType = type;

    this.docTypeSelected.emit(type.docTypeId);

    this.dropdownOpen = false;
    this.searchTerm = '';
  }

  toggleCreate() {
    this.creatingNewDocType = !this.creatingNewDocType;
    this.dropdownOpen = false;
  }
}
