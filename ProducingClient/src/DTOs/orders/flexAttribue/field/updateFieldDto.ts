export interface UpdateFieldDto {
    key: string;
    name: string;
    scope: string;
    type: string;
    shareable: boolean;
    filterable: boolean;
    isMultiUse: boolean;
}