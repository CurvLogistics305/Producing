import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule, NgModel } from '@angular/forms';

@Component({
  selector: 'app-documents-modal',
  templateUrl: './documents-modal.component.html',
  styleUrls: ['./documents-modal.component.css'],
  standalone: true,
  imports: [FormsModule],
})
export class DocumentsModalComponent {
  documentTitle: string = '';
  docType = {
    type: '',
    description: '',
  };
  selectedFiles: File[] = [];

  @Output() documentCreated = new EventEmitter<any>();

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input?.files) {
      this.selectedFiles = Array.from(input.files);
    }
  }

  onSubmit(): void {
    const newDocument = {
      title: this.documentTitle,
      type: this.docType.type,
      description: this.docType.description,
      files: this.selectedFiles,
    };

    this.documentCreated.emit(newDocument);

    // Reset form
    this.documentTitle = '';
    this.docType = { type: '', description: '' };
    this.selectedFiles = [];
  }
}
