export interface UpdateTaskDto {
    name: string;
    description: string;
    completed: boolean;
    overdue: boolean;
    dueDate: Date;
    assigneeId: string;
}