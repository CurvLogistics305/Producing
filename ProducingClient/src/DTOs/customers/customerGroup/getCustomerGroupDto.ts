export interface GetCustomerGroupDto {
    customerId: number;
    groupId: number;
    assignedOn: Date;
    role: string;
    status: string;
}