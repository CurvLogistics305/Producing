import { QuickBooksCustomer } from "./quickbooks-customer";

export interface QuickBooksCustomerQueryResponsee {
    queryResponse: {
        customer: QuickBooksCustomer[];
    };
}