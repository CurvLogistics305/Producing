import { ViewerTypeEnum } from "../enums/viewerTypeEnum";

export type ViewerType =
    | ViewerTypeEnum.GOOGLE
    | ViewerTypeEnum.OFFICE
    | ViewerTypeEnum.MAMMOTH
    | ViewerTypeEnum.PDF
    | ViewerTypeEnum.URL
    | ViewerTypeEnum.IFRAME
    | ViewerTypeEnum.UNSUPPORTED;