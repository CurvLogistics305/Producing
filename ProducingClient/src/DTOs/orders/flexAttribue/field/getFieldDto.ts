export interface GetFieldDto {
    fieldId: number;
    key: string;
    name: string;
    scope: string;
    type: string;
    shareable: boolean;
    filterable: boolean;
    isMultiUse: boolean;
}