export interface GetReminderDto {
    reminderId: number;
    flex: number;
    reminderType: string;
    date: Date;
    hasTime: boolean;
}