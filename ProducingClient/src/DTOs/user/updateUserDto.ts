export interface UpdateUserDto {
    firstName: string; // User's first name
    lastName: string; // User's last name
    email?: string; // User's email (optional, may be phased out)
    title?: string; // Job title (optional)
    avatarUrl?: string; // URL to the user's avatar image (optional)

    //Accounting interest field
    commissionRate?: number | null;

    contactInfoId?: number;
    enableNotifications?: boolean; // Flag to enable notifications for the user

    isActive?: boolean;
}