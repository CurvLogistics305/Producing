export interface FilterConfig {
    key: string; // actual DTO/backend field
    label: string; // label for UI
    type: 'text' | 'dropdown' | 'date-range' | 'number' | 'boolean';
    options?: { label: string; value: any }[];
    searchable?: boolean; // renders a type-to-search combobox instead of a plain <select>
}

export interface FilterField {
    key: string;
    label: string;
    type: 'text' | 'number' | 'date' | 'checkbox';
    operator: 'equals' | 'contains' | 'gt' | 'lt';
}