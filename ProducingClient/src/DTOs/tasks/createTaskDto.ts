export interface CreateTaskDto {
    name: string;
    description: string;
    completed: boolean;
    overdue: boolean;
    dueDate: Date;
    createdById: string;
    assigneeId: string;
}