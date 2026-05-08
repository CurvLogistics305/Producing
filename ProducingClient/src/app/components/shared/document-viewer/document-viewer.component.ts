import { Component, Inject, Input, OnChanges, SimpleChanges } from '@angular/core';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { ViewerTypeEnum } from '../enums/viewerTypeEnum';
import { DocumentViewerService } from 'src/services/shared/document-viewer.service';
import { NgxDocViewerComponent, NgxDocViewerModule } from 'ngx-doc-viewer';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-document-viewer',
  templateUrl: './document-viewer.component.html',
  styleUrls: ['./document-viewer.component.css'],
  standalone: true,
  imports: [
    CommonModule,
    NgxDocViewerModule
  ]
})
export class DocumentViewerComponent implements OnChanges {
  @Input() fileUrl?: string; // File URL
  @Input() contentType?: string; // File content type
  viewerType: ViewerTypeEnum = ViewerTypeEnum.UNSUPPORTED; // Initialize to unsupported to handle default cases
  viewerUrl?: string; // URL for external viewer

  constructor(
    private documentViewerService: DocumentViewerService,
    @Inject(MAT_DIALOG_DATA) public data: { fileUrl: string; contentType: string } // Injected data from MAT_DIALOG_DATA
  ) {
    console.log('Injected Data:', data); // Log injected data
    if (data) {
      this.fileUrl = data.fileUrl || '';
      this.contentType = data.contentType || '';
      console.log('Constructor - File URL:', this.fileUrl);
      console.log('Constructor - Content Type:', this.contentType);
      this.viewerType = this.documentViewerService.getViewerType(this.contentType);
      console.log('Constructor - Viewer Type:', this.viewerType);
      this.viewerUrl = this.documentViewerService.generateViewerUrl(this.fileUrl, this.viewerType);
      console.log('Constructor - Viewer Url:', this.viewerUrl);
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    console.log('Changes:', changes);
    if (changes['contentType'] && this.contentType) {
      console.log('Content Type:', this.contentType);
      this.viewerType = this.documentViewerService.getViewerType(this.contentType);
      console.log('Resolved Viewer Type:', this.viewerType);
      this.viewerUrl = this.documentViewerService.generateViewerUrl(this.fileUrl!, this.viewerType);
      console.log('Generated Viewer URL:', this.viewerUrl);
    }
  }
}
