import { SearchItemDto } from "./searchItemDto";

export interface GlobalSearchResultDto {
    customers: SearchItemDto[];
    orders: SearchItemDto[];
    carriers: SearchItemDto[];
    products: SearchItemDto[];
    contacts: SearchItemDto[];
    documents: SearchItemDto[];
}