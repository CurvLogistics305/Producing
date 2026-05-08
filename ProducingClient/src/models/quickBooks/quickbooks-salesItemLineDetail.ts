import { QuickBooksItemRef } from "./quickbooks-itemRef";
import { QuickBooksTaxCodeRef } from "./quickbooks-taxCodeRef";

export interface QuickBooksSalesItemLineDetails {
    itemRef: QuickBooksItemRef;
    unitPrice: number;
    qty: number;
    taxCodeRef: QuickBooksTaxCodeRef;
}