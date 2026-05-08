export interface UpdatePaymentTermDto {
    name: string;
    terms: string;
    paymentTermType: string;
    default: boolean;
    paymentMethodId: number;
    daysToPay: number;
    category: string;
    active: boolean;
    deleted: boolean;
}