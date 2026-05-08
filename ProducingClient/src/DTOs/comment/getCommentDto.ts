export interface GetCommentDto {
    commentId: number;
    userId: string;
    message: string;
    isPrivate: boolean;
    posted?: Date;
    edited?: Date;
}