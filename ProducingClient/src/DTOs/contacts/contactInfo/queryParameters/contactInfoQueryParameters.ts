import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export interface ContactInfoQueryParameters extends PagedQueryParametersBase {
    name: string;
    title: string;
    nickName: string;
    dateOfBirthFrom: Date;
    dateOfBirthTo: Date;
}