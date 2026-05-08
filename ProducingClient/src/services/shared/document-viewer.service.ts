import { Injectable } from '@angular/core';
import { Observable, of, switchMap } from 'rxjs';
import { ApiService } from '../global/api.service';
import { ViewerTypeEnum } from 'src/app/components/shared/enums/viewerTypeEnum';
import { FileTypeEnum } from 'src/app/components/shared/enums/fileTypeEnum';
import { FormatTypeEnum } from 'src/app/components/shared/enums/formatTypeEnum';
import { Filetype } from 'src/app/components/shared/types/fileType';
import { FormatType } from 'src/app/components/shared/types/formatType';

@Injectable({
  providedIn: 'root',
})
export class DocumentViewerService {
  constructor(private apiService: ApiService) { }

  // Map content types to ViewerTypeEnum
  private typeMapping: Record<string, ViewerTypeEnum> = {
    'application/pdf': ViewerTypeEnum.PDF,
    'application/vnd.openxmlformats-officedocument.wordprocessingml.document': ViewerTypeEnum.OFFICE,
    'application/msword': ViewerTypeEnum.OFFICE,
    'text/plain': ViewerTypeEnum.URL,
    'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet': ViewerTypeEnum.OFFICE,
    'application/vnd.ms-excel': ViewerTypeEnum.OFFICE,
    'application/vnd.openxmlformats-officedocument.presentationml.presentation': ViewerTypeEnum.OFFICE,
    'application/vnd.ms-powerpoint': ViewerTypeEnum.OFFICE,
    'image/jpeg': ViewerTypeEnum.URL,
    'image/png': ViewerTypeEnum.URL,
    'text/csv': ViewerTypeEnum.URL,
  };

  // Determine the appropriate viewer for a file content type
  // getViewerType(contentType: string): ViewerTypeEnum {
  //   const viewerType = this.typeMapping[contentType] || ViewerTypeEnum.UNSUPPORTED;
  //   console.log('getViewerType - Content Type:', contentType, 'Resolved Viewer Type:', viewerType);
  //   return viewerType;
  // }
  getViewerType(contentType: string): ViewerTypeEnum {
    if (!contentType) return ViewerTypeEnum.UNSUPPORTED;

    const lower = contentType.toLowerCase().trim();

    // Flexible matching — catches "application/pdf", "application/pdf; charset=utf-8", etc.
    if (lower.includes('pdf')) return ViewerTypeEnum.PDF;
    if (lower.includes('officedocument') || lower.includes('msword') || lower.includes('excel') || lower.includes('powerpoint'))
      return ViewerTypeEnum.OFFICE;
    if (lower.startsWith('image/') || lower.includes('text/'))
      return ViewerTypeEnum.URL;

    // fallback to strict map
    return this.typeMapping[lower] || ViewerTypeEnum.UNSUPPORTED;
  }

  // Determine the appropriate viewer based on file type and format
  determineViewerType(filetype: Filetype, format: FormatType): string {
    if (filetype === FileTypeEnum.PDF && format === FormatTypeEnum.PDF_URL) {
      return ViewerTypeEnum.GOOGLE; // Use Google Viewer for PDF URL
    }

    if (filetype === FileTypeEnum.PDF && format === FormatTypeEnum.PDF_BASE64) {
      return ViewerTypeEnum.PDF; // Use native PDF Viewer for base64
    }

    if (filetype === FileTypeEnum.DOCX && format === FormatTypeEnum.DOCX_URL) {
      return ViewerTypeEnum.OFFICE; // Use Office Viewer for DOCX URL
    }

    if (filetype === FileTypeEnum.DOCX && format === FormatTypeEnum.DOCX_BASE64) {
      return ViewerTypeEnum.MAMMOTH; // Use Mammoth for DOCX base64
    }

    // Add additional logic for other file types and formats
    return ViewerTypeEnum.UNSUPPORTED; // Default to unsupported
  }

  // Convert a Blob to a Base64 string
  convertBlobToBase64(blob: Blob): Promise<string> {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.onloadend = () => {
        resolve(reader.result as string);
      };
      reader.onerror = reject;
      reader.readAsDataURL(blob);
    });
  }

  // Fetch file as Base64 (reused from FileService for consistency)
  fetchFileAsBase64(fileId: string): Observable<string> {
    return this.apiService.getBlob(`files/download/${fileId}`).pipe(
      switchMap((blob) => {
        return new Observable<string>((observer) => {
          const reader = new FileReader();
          reader.onloadend = () => {
            observer.next(reader.result as string);
            observer.complete();
          };
          reader.onerror = (error) => observer.error(error);
          reader.readAsDataURL(blob);
        });
      })
    );
  }

  // Generate viewer URL for external renderers (e.g., Google Viewer)
  generateViewerUrl(filePath: string, viewerType: ViewerTypeEnum): string {
    switch (viewerType) {
      case ViewerTypeEnum.GOOGLE:
        return `https://docs.google.com/gview?embedded=true&url=${encodeURIComponent(filePath)}`;
      case ViewerTypeEnum.OFFICE:
        return `https://view.officeapps.live.com/op/embed.aspx?src=${encodeURIComponent(filePath)}`;
      default:
        return filePath; // For native viewers or unsupported cases
    }
  }
}
