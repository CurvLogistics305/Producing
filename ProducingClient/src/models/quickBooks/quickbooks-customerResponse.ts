import { QuickBooksCustomer } from "./quickbooks-customer";

export interface QuickBooksCustomerResponse {
    queryResponse: {
        customer: QuickBooksCustomer[];
    };
    time: string;
}