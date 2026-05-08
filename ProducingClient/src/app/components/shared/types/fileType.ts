import { FileTypeEnum } from "../enums/fileTypeEnum";

export type Filetype =
    | FileTypeEnum.PDF
    | FileTypeEnum.DOCX
    | FileTypeEnum.DOC
    | FileTypeEnum.XLSX
    | FileTypeEnum.XLS
    | FileTypeEnum.PPTX
    | FileTypeEnum.PPT
    | FileTypeEnum.JPEG
    | FileTypeEnum.PNG
    | FileTypeEnum.CSV
    | FileTypeEnum.TXT;
