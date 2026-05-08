import { TemplateRef } from "@angular/core";

export type ChildRowRenderType = 'list' | 'table' | 'custom';

export interface ChildRowConfig<T = any, TChild = any> {
    enabled: boolean;

    // how to fetch children
    getChildren: (parent: T) => TChild[];

    // rendering mode
    type?: ChildRowRenderType;

    // optional template (advanced use)
    template?: TemplateRef<any>;

    // interaction
    clickable?: boolean;

    // behavior hook
    onChildClick?: (child: TChild, parent: T) => void;

    // optional display helpers
    titleAccessor?: (child: TChild) => string;
}