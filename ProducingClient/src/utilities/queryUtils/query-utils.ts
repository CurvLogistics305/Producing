import { HttpParams } from "@angular/common/http";
import { PagedQueryParametersBase } from "src/models/queryParameters/pagedQueryParametersBase";

export function createDefaultQueryParams<T extends PagedQueryParametersBase>(
    overrides?: Partial<T>
): T {
    return {
        pageNumber: 1,
        pageSize: 10,
        sortBy: 'createdDate',
        sortDirection: 'desc',
        searchTerm: '',
        ...(overrides || {})
    } as T;
}

export function toHttpParams(query: Record<string, any>): HttpParams {
    let params = new HttpParams();

    for (const [key, value] of Object.entries(query)) {
        if (value == null || value === '') continue;

        if (typeof value === 'object' && 'from' in value && 'to' in value) {
            if (value.from) params = params.set(`${key}From`, value.from);
            if (value.to) params = params.set(`${key}To`, value.to);
        } else {
            params = params.set(key, value instanceof Date ? value.toISOString() : value.toString());
        }
    }

    return params;
}

//SAMPLE:
// const params: OrderQueryParameters = createDefaultQueryParams<OrderQueryParameters>({
//   customerId: 123,
//   sortBy: 'startDate'
// });

// const httpParams = this.api.convertToHttpParams(params);
