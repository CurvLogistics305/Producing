export interface CreateCustomerGroupDto {
    customerId: number;
    groupId: number;
    assignedOn: Date;
    role: string;
    status: string;
}