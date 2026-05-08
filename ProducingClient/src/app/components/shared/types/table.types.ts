export interface TableColumnDef {
    field: string; // matches object property
    label: string;
    sortable?: boolean;
    width?: string;
    // accessor?: (row: any) => string;
    accessor?: (row: any) => string | null;
    isLink?: boolean;
}
