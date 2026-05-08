export interface User {
    token: string;
    userId: string;
    firstName: string;
    lastName: string;
    email: string;
    avatar: string;
    contactInfoId: number;
    enableNotifications?: boolean;

    avatarUrl?: string; // Original avatar URL
    roles?: string[];

    isActive: boolean;
    deactivatedOn?: Date;
}
