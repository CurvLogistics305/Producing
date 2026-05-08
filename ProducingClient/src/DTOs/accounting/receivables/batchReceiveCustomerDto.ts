export interface BatchReceiveCustomerDto {
  checkNumber: string;
  receivedDate: string;
  notes: string;
  allocations: { orderId: number; amount: number }[];
}
