import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CreateDocumentTemplateDto } from 'src/DTOs/document/documentTemplate/createDocumentTemplateDto';
import { DocumentTemplateService } from 'src/services/components/documents/document-template.service';

@Component({
  selector: 'app-create-document-template',
  templateUrl: './create-document-template.component.html',
  styleUrl: './create-document-template.component.css',
  standalone: true,
  imports: [CommonModule, FormsModule]
})
export class CreateDocumentTemplateComponent {
  //NOTE: kthe n DTOja
  createDocumentTemplate: CreateDocumentTemplateDto = {
    name: '',
    templateCode: '',
    version: 1,
    htmlContent: '',
    cssContent: '',
    schemaJson: '',
    isActive: true
  };

  constructor(private documentTemplateService: DocumentTemplateService,
    private router: Router) { }

  save() {
    this.documentTemplateService.create(this.createDocumentTemplate).subscribe({
      next: () => this.router.navigate(['/documents/templates']),
      error: (err) => console.error('Template creation failed', err)
    });
  }
}