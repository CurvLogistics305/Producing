export interface CreateBillingDto {
  faxNumber: string;
  toName: string;
  creditLimit: number;
  thirdParty: boolean;
  careOf: string;
  paymentTermId: number;
  billingAddressId: number;
  billingEmailId: number;
  billingPhoneId: number;
  instructions: string;
  customerPaysUnloading: boolean;
  billingContactId: number;
  deleted: boolean;
  customerId: number;
}
