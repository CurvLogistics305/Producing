export interface GetEmailDto {
    emailId: number;
    emailAddress: string;
    type: string;
    isPrimary: boolean;

    contactInfoId: number | null;
    customerId: number | null;
    carrierId: number | null;

    createdDate?: Date;

    //CI Management Only
    isNew?: boolean;     // ✅ Track if this is newly added
    isEdited?: boolean;  // ✅ Track if this is edited
    isDeleted?: boolean; // ✅ Track if this is marked for deletion
}
