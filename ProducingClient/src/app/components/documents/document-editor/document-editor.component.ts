import { CommonModule } from "@angular/common";
import { Component, OnInit } from "@angular/core";
import { FormsModule, ReactiveFormsModule, FormGroup, FormBuilder, FormControl, Validators } from "@angular/forms";
import { MatDialog } from "@angular/material/dialog";
import { DomSanitizer } from "@angular/platform-browser";
import { ActivatedRoute } from "@angular/router";
import { CreateDocumentInstanceDto } from "src/DTOs/document/documentInstance/createDocumentInstanceDto";
import { GetDocumentTemplateDto } from "src/DTOs/document/documentTemplate/getDocumentTemplateDto";
import { DocumentInstanceService } from "src/services/components/documents/document-instance.service";
import { DocumentTemplateService } from "src/services/components/documents/document-template.service";
import { UserService } from "src/services/shared/user.service";
import { DocumentViewerComponent } from "../document-viewer/document-viewer.component";

@Component({
  selector: 'app-document-editor',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    DocumentViewerComponent
  ],
  templateUrl: './document-editor.component.html'
})
export class DocumentEditorComponent implements OnInit {
  template!: GetDocumentTemplateDto;
  form!: FormGroup<{ [key: string]: FormControl<any> }>;
  previewHtml = '';
  loading = false;

  constructor(
    private route: ActivatedRoute,
    private documentTemplateService: DocumentTemplateService,
    private documentInstanceService: DocumentInstanceService,
    private fb: FormBuilder,
    private sanitizer: DomSanitizer,
    private dialog: MatDialog,
    private userService: UserService,
  ) { }

  ngOnInit() {
    const id = +this.route.snapshot.paramMap.get('templateId')!;
    this.documentTemplateService.getById(id).subscribe(t => {
      this.template = t;
      const schema = t.schemaJson ? JSON.parse(t.schemaJson) : { fields: [] };
      this.form = this.buildForm(schema);
    });
  }

  buildForm(schema: any): FormGroup {
    const group: Record<string, any> = {};
    (schema.fields ?? []).forEach((f: any) => {
      group[f.key] = new FormControl(f.default ?? null, f.required ? Validators.required : []);
    });
    return this.fb.group(group);
  }

  // doPreview() {
  //   this.loading = true;
  //   this.documentInstanceService.previewHtml(this.template.documentTemplateId, { model: this.form.value })
  //     .subscribe(html => {
  //       this.previewHtml = html;
  //       this.loading = false;
  //     }, _ => this.loading = false);
  // }

  doPreview() {
    this.loading = true;
    this.documentInstanceService.previewHtml(this.template.documentTemplateId, JSON.stringify(this.form.value))
      .subscribe({
        next: (base64Pdf: string) => {
          const pdfBlob = this.base64ToBlob(base64Pdf, 'application/pdf');
          const pdfUrl = URL.createObjectURL(pdfBlob);

          this.dialog.open(DocumentViewerComponent, {
            data: { fileUrl: pdfUrl, contentType: 'application/pdf' },
            width: '80%',
            height: '80%',
          });

          this.loading = false;
        },
        error: () => this.loading = false,
      });
  }

  //NOTE: Consider moving it to file-service or logical alternative
  private base64ToBlob(base64: string, type: string): Blob {
    const byteCharacters = atob(base64);
    const byteArrays = [];
    for (let offset = 0; offset < byteCharacters.length; offset += 512) {
      const slice = byteCharacters.slice(offset, offset + 512);
      const byteNumbers = new Array(slice.length);
      for (let i = 0; i < slice.length; i++) {
        byteNumbers[i] = slice.charCodeAt(i);
      }
      byteArrays.push(new Uint8Array(byteNumbers));
    }
    return new Blob(byteArrays, { type });
  }

  saveDraft() {
    const dto: CreateDocumentInstanceDto = {
      documentTemplateId: this.template.documentTemplateId,
      title: `${this.template.templateCode} Draft`,
      dataJson: JSON.stringify({ model: this.form.value }),
      userId: this.userService.currentUserValue?.userId
    };
    this.documentInstanceService.create(dto).subscribe(i => {
      // optionally navigate to instances list
    });
  }

  exportPdf(instanceId: number) {
    this.documentInstanceService.exportPdf(instanceId).subscribe(fileId => {
      // open using your DocumentViewerComponent if you expose a URL
      // e.g. /api/files/download/{fileId}
      this.dialog.open(DocumentViewerComponent, {
        data: { fileUrl: `/api/files/download/${fileId}`, contentType: 'application/pdf' },
        width: '80%', height: '80%'
      });
    });
  }

  get previewSafeHtml() {
    return this.sanitizer.bypassSecurityTrustHtml(this.previewHtml || '<div style="padding:1rem;color:#888">No preview</div>');
  }
}
