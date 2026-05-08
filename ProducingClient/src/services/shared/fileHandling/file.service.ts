import { Injectable } from "@angular/core";
import { ApiService } from "src/services/global/api.service";
import { Observable, throwError } from "rxjs";
import { AppFile } from "src/models/global/appFile";
import { environment } from "src/environments/environment";
import { HttpEvent, HttpParams } from "@angular/common/http";

@Injectable({
  providedIn: 'root'
})
export class FileService {
  private readonly path = 'Files';

  constructor(private apiService: ApiService) { }

  getFileMetadata(fileId: string): Observable<AppFile> {
    return this.apiService.get<AppFile>(`${this.path}/metadata/${fileId}`);
  }

  uploadFile(file: File, type: string, userId: string, documentId?: number): Observable<AppFile> {
    if (!file || file.size === 0) {
      return throwError(() => new Error('File is empty'));
    }

    const formData = new FormData();
    formData.append('file', file, file.name);

    let queryParams = new HttpParams().set('type', type).set('userId', userId);
    if (documentId) {
      queryParams = queryParams.set('documentId', documentId.toString());
    }

    return this.apiService.post<AppFile, FormData>(
      `${this.path}/upload`,
      formData,
      { params: queryParams } // Use HttpParams here
    );
  }

  //Dedicated for the Progress-enabled upload (large files / UX feedback)
  uploadFileWithProgress(
    file: File,
    type: string,
    userId: string,
    documentId?: number
  ): Observable<HttpEvent<AppFile>> {

    if (!file || file.size === 0) {
      return throwError(() => new Error('File is empty'));
    }

    const formData = new FormData();
    formData.append('file', file, file.name);

    let queryParams = new HttpParams()
      .set('type', type)
      .set('userId', userId);

    if (documentId) {
      queryParams = queryParams.set('documentId', documentId.toString());
    }

    return this.apiService.postWithProgress<AppFile>(
      `${this.path}/upload`,
      formData,
      { params: queryParams }
    );
  }

  editFileWithProgress(
    fileId: string,
    newFile: File | null,
    type: string,
    userId: string,
    documentId?: number
  ): Observable<HttpEvent<AppFile>> {

    const formData = new FormData();

    if (newFile) {
      formData.append('file', newFile, newFile.name);
    }

    let queryParams = new HttpParams()
      .set('type', type)
      .set('identifier', userId);

    if (documentId !== undefined && documentId !== null) {
      queryParams = queryParams.set('documentId', documentId.toString());
    }

    return this.apiService.putWithProgress<AppFile>(
      `${this.path}/edit/${fileId}`,
      formData,
      { params: queryParams }
    );
  }

  downloadFile(fileId: string): Observable<Blob> {
    return this.apiService.getBlob(`${this.path}/download/${fileId}`);
  }

  editFile(fileId: string, newFile: File | null, type: string, userId: string, documentId?: number): Observable<AppFile> {
    const formData = new FormData();
    if (newFile) {
      formData.append('file', newFile, newFile.name);
    }

    // Convert the query parameters object to HttpParams
    let queryParams = new HttpParams()
      .set('type', type)
      .set('identifier', userId);

    if (documentId !== undefined && documentId !== null) {
      queryParams = queryParams.set('documentId', documentId.toString());
    }

    return this.apiService.put<AppFile, FormData>(`${this.path}/edit/${fileId}`, formData, {
      params: queryParams,
    });
  }

  deleteFile(fileId: string): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/delete/${fileId}`);
  }

  getFilesByDocumentId(documentId: number): Observable<AppFile[]> {
    return this.apiService.get<AppFile[]>(`${this.path}/by-document/${documentId}`);
  }

  getFilesByUser(userId: string): Observable<AppFile[]> {
    return this.apiService.get<AppFile[]>(`${this.path}/by-user/${userId}`);
  }

  getUserAvatarFile(userId: string): Observable<AppFile | null> {
    return this.apiService.get<AppFile | null>(`${this.path}/avatar/${userId}`);
  }

  // Fetch and convert file to Base64
  convertFileToBase64(fileId: string): Observable<string> {
    return this.apiService.get<string>(`${this.path}/convert-to-base64/${fileId}`);
  }

  constructFileUrl(filePath: string): string {
    const sanitizedFilePath = filePath.startsWith('/') ? filePath : `/${filePath}`;
    return `${environment.serverBaseUrl}${sanitizedFilePath}`;
  }

  constructFileUrlFromId(fileId: string): string {
    return `${environment.apiUrl}/api/files/download/${fileId}`;
  }

  // Generate a preview URL for client-side preview
  generatePreview(file: File): Promise<string> {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = () => resolve(reader.result as string);
      reader.onerror = reject;
      reader.readAsDataURL(file);
    });
  }

  resolveFileUrl(file: AppFile): string {
    return this.constructFileUrl(file.filePath);
  }
}

// editFile(fileId: string, newFile: File, type: string, identifier: string): Observable<AppFile> {
//   const formData = new FormData();
//   formData.append('file', newFile, newFile.name);

//   // Convert the query parameters object to HttpParams
//   const queryParams = new HttpParams()
//     .set('type', type)
//     .set('identifier', identifier);

//   return this.apiService.put<AppFile, FormData>(
//     `files/edit/${fileId}`,
//     formData,
//     { params: queryParams } // Use HttpParams here
//   );
// }

// export class FileService {

//   constructor(private apiService: ApiService) { }

//   getFileMetadata(fileId: string): Observable<AppFile> {
//     return this.apiService.get<AppFile>(`files/metadata/${fileId}`);
//   }

//   uploadFile(file: File): Observable<AppFile> {
//     if (!file || file.size === 0) {
//       throw new Error('File is empty');
//     }

//     //Rework allowed types
//     // const allowedTypes = ['image/jpeg', 'image/png', 'application/pdf'];

//     // if (!allowedTypes.includes(file.type)) {
//     //   throw new Error('File type is not allowed');
//     // }

//     const formData = new FormData();
//     formData.append('file', file, file.name);

//     return this.apiService.post<AppFile, FormData>(`files/upload`, formData);
//   }

//   // downloadFile(fileId: string): Observable<Blob> {
//   //   return this.apiService.get<Blob>(`files/download/${fileId}`, { responseType: 'blob' as 'json' });
//   // }
//   downloadFile(fileId: string): Observable<Blob> {
//     return this.apiService.getBlob(`files/download/${fileId}`);
//   }

//   editFile(fileId: string, newFile: File): Observable<AppFile> {
//     if (!newFile || newFile.size === 0) {
//       throw new Error('File is empty');
//     }

//     //Rework types
//     const allowedTypes = ['image/jpeg', 'image/png', 'application/pdf'];
//     if (!allowedTypes.includes(newFile.type)) {
//       throw new Error('File type is not allowed');
//     }

//     const formData = new FormData();
//     formData.append('file', newFile, newFile.name);

//     return this.apiService.put<AppFile, FormData>(`files/edit/${fileId}`, formData);
//   }

//   deleteFile(fileId: string): Observable<void> {
//     return this.apiService.delete<void>(`files/delete/${fileId}`);
//   }

//   constructFileUrl(filePath: string): string {
//     return `${environment.serverBaseUrl}${filePath}`;
//   }
// }
