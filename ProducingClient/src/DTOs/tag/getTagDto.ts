export interface GetTagDto {
    tagId: number;
    tagName: string;
    tagDescription: string;
    type: string;
    scope: string;
    isEnabled: boolean;
}