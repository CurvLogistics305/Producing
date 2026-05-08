export interface CreatePaymentMethodDto {
    paymentType: string;
    payTo: string;
    bankName: string;
    routingNumber: number;
    accountNumber: number;
    factor: string;
    accountType: string;
    addressId: number;
    currency: string;
}