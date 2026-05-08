export interface CreateTagDto {
    tagName: string;
    tagDescription: string;
    type: string;
    scope: string;
    isEnabled: boolean;
}