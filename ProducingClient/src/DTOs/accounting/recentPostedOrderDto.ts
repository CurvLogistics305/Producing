export interface RecentPostedOrderDto {
    orderId: number;
    poNumber: number;
    customer: string;
    amount: number;
    shipDate: string;
    status: string;
}