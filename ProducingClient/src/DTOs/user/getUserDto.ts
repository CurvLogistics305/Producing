export interface GetUserDto {
    userId: string; // Unique identifier for the user
    firstName: string; // User's first name
    lastName: string; // User's last name
    email?: string; // User's email (optional, may be phased out)
    title?: string; // Job title (optional)
    avatarUrl?: string; // URL to the user's avatar image (optional)
    roles?: string[];

    //Accounting interest field
    commissionRate?: number | null;

    contactInfoId?: number;
    enableNotifications?: boolean;

    isActive?: boolean;
    deactivatedOn?: Date;

    createdById?: string;
    createdAt?: Date;

    updatedById?: string;
    updatedAt?: Date;
}

// emailIds: number[];
// phoneIds: number[];
// addressIds: number[];