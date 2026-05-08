export interface PagedQueryParametersBase {
    searchTerm?: string;

    pageNumber: number;
    pageSize: number;

    sortBy: string;
    sortDirection: 'asc' | 'desc';
}

//sample
// const orderQuery = createDefaultQueryParams<OrderQueryParameters>({
//   customerId: 5
// });

// const customerQuery = createDefaultQueryParams<CustomerQueryParameters>({
//   customerStatusId: 3
// });

// const genericQuery = createDefaultQueryParams();
