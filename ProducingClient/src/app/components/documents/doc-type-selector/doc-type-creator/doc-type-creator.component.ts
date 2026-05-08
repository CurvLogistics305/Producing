import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateDocTypeDto } from 'src/DTOs/document/docType/createDocTypeDto';
import { GetDocTypeDto } from 'src/DTOs/document/docType/getDocTypeDto';
import { DocTypeService } from 'src/services/components/documents/doc-type.service';

@Component({
  selector: 'app-doc-type-creator',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './doc-type-creator.component.html',
  styleUrl: './doc-type-creator.component.css'
})
export class DocTypeCreatorComponent {
  @Output() docTypeCreated = new EventEmitter<GetDocTypeDto>();

  newDocType: CreateDocTypeDto = {
    type: '',
    description: ''
  };

  constructor(
    private docTypeService: DocTypeService,
    private toastr: ToastrService
  ) { }

  createDocType(): void {
    if (!this.newDocType.type) {
      this.toastr.warning('Type cannot be empty.');
      return;
    }

    this.docTypeService.createDocType(this.newDocType).subscribe({
      next: (createdDocType) => {
        this.toastr.success('Document type created successfully!');
        this.docTypeCreated.emit(createdDocType);
        this.resetForm();
      },
      error: () => this.toastr.error('Failed to create document type.')
    });
  }

  private resetForm(): void {
    this.newDocType = { type: '', description: '' };
  }
}