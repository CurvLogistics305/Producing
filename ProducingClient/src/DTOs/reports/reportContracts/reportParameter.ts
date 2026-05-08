export interface ReportParameter {
    reportParameterId?: number;
    reportId?: number;
    name: string;       // "i.ShipDate"
    label: string;      // "Ship Date"
    type: 'date' | 'text' | 'number' | 'select';
    operator: 'between' | '=' | 'in' | 'like';
    required: boolean;
}
