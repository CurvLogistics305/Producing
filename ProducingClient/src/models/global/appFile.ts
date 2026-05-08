export interface AppFile {
    fileId: string;
    fileName: string;
    filePath: string;
    contentType: string;
    size: number;
    uploadedOn: Date;
    type?: string; // Optional, if needed
    userId?: string; // Optional, if needed

    documentId?: number;
}