export interface BatchPayVendorDto {
  checkNumber: string;
  paidDate: string;
  notes: string;
  allocations: { orderProductId: number; amount: number; constituentOrderProductIds?: number[] }[];
}
