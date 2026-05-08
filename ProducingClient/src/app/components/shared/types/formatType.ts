import { FormatTypeEnum } from "../enums/formatTypeEnum";

export type FormatType =
    | FormatTypeEnum.NONE
    | FormatTypeEnum.PDF_URL
    | FormatTypeEnum.PDF_BASE64
    | FormatTypeEnum.DOCX_URL
    | FormatTypeEnum.DOCX_BASE64
    | FormatTypeEnum.DOC_URL
    | FormatTypeEnum.DOC_BASE64
    | FormatTypeEnum.XLSX_URL
    | FormatTypeEnum.XLSX_BASE64
    | FormatTypeEnum.XLS_URL
    | FormatTypeEnum.XLS_BASE64
    | FormatTypeEnum.PPTX_URL
    | FormatTypeEnum.PPTX_BASE64
    | FormatTypeEnum.PPT_URL
    | FormatTypeEnum.PPT_BASE64
    | FormatTypeEnum.IMAGE_URL
    | FormatTypeEnum.IMAGE_BASE64
    | FormatTypeEnum.TEXT_URL
    | FormatTypeEnum.TEXT_BASE64;
