export interface CreateCommentDto {
    userId: string;
    message: string;
    isPrivate: boolean;
}