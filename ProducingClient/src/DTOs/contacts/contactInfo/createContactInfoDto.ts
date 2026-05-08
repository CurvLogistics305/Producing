export interface CreateContactInfoDto {
    name: string;
    title?: string;
    nickName?: string;
    dateOfBirth?: Date | null;

    createdById: string;
}