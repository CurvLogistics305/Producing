export interface ReportResultDto {
    reportId: number;
    reportName: string;
    executedById: string;
    executedOn: string; // ISO string

    columns: ReportColumnDto[];
    rows: any[][]; // row-major format
    totals?: Record<string, number>;
    fileId?: string;
    fileName?: string;
    contentType?: string;
}

export interface ReportQueryDefinition {
    from: string;               // e.g. "Invoices i"
    joins: JoinDef[];           // allowed joins
    select: SelectDef[];        // columns
    where: FilterDef[];         // filters -> parameters
    groupBy: string[];          // optional
    orderBy: OrderDef[];        // optional
    top?: number;               // optional
}

export interface JoinDef {
    type: 'INNER' | 'LEFT';
    table: string;              // e.g. "Customers c"
    on: string;                 // e.g. "i.CustomerId = c.CustomerId"
}

export interface SelectDef {
    expr: string;               // e.g. "u.FirstName + ' ' + u.LastName"
    alias: string;              // e.g. "Salesperson"
    format?: 'currency' | 'percent' | 'date' | string;
}

export type FilterOperator =
    '=' | '!=' | '>' | '<' | '>=' | '<=' | 'between' | 'in' | 'like';

export interface FilterDef {
    field: string;              // e.g. "i.ShipDate"
    op: FilterOperator;
    value?: any;                // scalar or { from, to } or array
}

export interface OrderDef {
    field: string;
    dir: 'ASC' | 'DESC';
}

/** Optional parameter metadata for dynamic forms */
export interface ReportParameter {
    reportParameterId: number;
    reportId: number;
    name: string;               // "i.ShipDate"
    label: string;              // "Ship Date"
    type: 'date' | 'text' | 'number' | 'select';
    operator: 'between' | '=' | 'in' | 'like' | string;
    required: boolean;
}

export interface ReportColumnDto {
    name: string;      // display label
    field: string;     // DB expression or alias
    dataType: string;  // "nvarchar" | "int" | "money" | "datetime"
    format?: string;   // "currency" | "percent" | "date"
}