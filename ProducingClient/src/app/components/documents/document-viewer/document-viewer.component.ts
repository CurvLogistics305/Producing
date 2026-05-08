import { NgIf, CommonModule } from '@angular/common';
import { Component, Inject, OnChanges, OnInit, SimpleChanges } from '@angular/core';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { DomSanitizer } from '@angular/platform-browser';
import { NgxDocViewerModule } from 'ngx-doc-viewer';
import { ViewerTypeEnum } from '../../shared/enums/viewerTypeEnum';
import { ViewerType } from '../../shared/types/viewerType';
import { DocumentViewerService } from 'src/services/shared/document-viewer.service';

@Component({
  selector: 'app-document-viewer',
  standalone: true,
  imports: [CommonModule, NgxDocViewerModule],
  templateUrl: './document-viewer.component.html',
  styleUrls: ['./document-viewer.component.css']
})
export class DocumentViewerComponent implements OnInit, OnChanges {
  fileUrl = '';
  contentType = '';

  readonly ViewerTypeEnum = ViewerTypeEnum;
  viewerType: ViewerTypeEnum = ViewerTypeEnum.UNSUPPORTED;

  viewerUrl = '';

  // constructor(
  //   @Inject(MAT_DIALOG_DATA) public data: { fileUrl: string; contentType: string },
  //   public sanitizer: DomSanitizer
  // ) { }
  constructor(
    private documentViewerService: DocumentViewerService,
    @Inject(MAT_DIALOG_DATA) public data: { fileUrl: string; contentType: string }
  ) {

    if (data) {
      this.fileUrl = data.fileUrl || '';
      this.contentType = data.contentType || '';
      this.viewerType = this.documentViewerService.getViewerType(this.contentType);
      this.viewerUrl = this.documentViewerService.generateViewerUrl(this.fileUrl, this.viewerType);
    }

    console.log('📄 DocumentViewer Init', {
      fileUrl: this.fileUrl,
      contentType: this.contentType,
      viewerType: this.viewerType,
      viewerUrl: this.viewerUrl
    });

  }

  ngOnInit() {

  }
  // ngOnInit(): void {
  //   this.fileUrl = this.data?.fileUrl || '';
  //   this.contentType = (this.data?.contentType || '').toLowerCase();
  //   this.viewerType = this.resolveViewer(this.fileUrl, this.contentType);

  //   if (this.viewerType === 'google') {
  //     // Google viewer needs a public/accessible URL.
  //     // If your URLs are protected, expose a short-lived signed/preview URL from the API.
  //     this.googleViewerUrl = this.fileUrl;
  //   }
  // }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['contentType'] && this.contentType) {
      this.viewerType = this.documentViewerService.getViewerType(this.contentType);
      this.viewerUrl = this.documentViewerService.generateViewerUrl(this.fileUrl, this.viewerType);
    }
  }

  private resolveViewer(url: string, ct: string): ViewerType {
    if (!url) return ViewerTypeEnum.UNSUPPORTED;
    if (ct.includes('pdf') || url.toLowerCase().endsWith('.pdf')) return ViewerTypeEnum.PDF;

    const officeExt = ['.doc', '.docx', '.xls', '.xlsx', '.ppt', '.pptx'];
    const isOfficeExt = officeExt.some(e => url.toLowerCase().endsWith(e));
    const isOfficeMime =
      ct.includes('officedocument') || ct.includes('msword') || ct.includes('excel') || ct.includes('powerpoint');

    if (isOfficeExt || isOfficeMime) return ViewerTypeEnum.GOOGLE;

    if (
      ct.startsWith('image/') ||
      ct.includes('text/') ||
      ct.includes('html') ||
      /\.(png|jpe?g|gif|svg|txt|htm|html)$/i.test(url)
    ) return ViewerTypeEnum.IFRAME;

    return ViewerTypeEnum.UNSUPPORTED;
  }
}