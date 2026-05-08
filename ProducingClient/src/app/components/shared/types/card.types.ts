export type Buckets<T> = Record<CardSectionName, CardSectionDef<T>[]>;

export interface SectionItem {
  text: string;
  cls?: string;
  icon?: string;
  type?: string;
  label?: string;
  content?: SectionItem[];
}

export interface CardVM<T> {
  item: T;
  id: number | string;
  header: SectionItem[];
  subheader: SectionItem[];
  body: SectionItem[];
  footer: SectionItem[];
  badge: SectionItem[];
  actions: SectionItem[];
  hasChildren: boolean;
  expanded: boolean;
  childTitle: string;
  childCount: number;
  expandHint: string;
  children?: Array<{ item: T; title: string }>;

  meta?: CardMeta | null;
}

export type CardSectionName =
  | 'header'
  | 'subheader'
  | 'body'
  | 'footer'
  | 'badge'
  | 'actions';

export interface CardMeta {
  created?: string | Date | null;
  updated?: string | Date | null;
  author?: {
    name: string;
    avatarUrl?: string;
    href?: string;  // optional link (profile)
  } | null;
}

export interface CardSectionDef<T = any> {
  /** Dot path (e.g., "orderId", "customer.name"). Optional if you use accessor. */
  key?: string;
  label?: string | ((row: T) => string);
  section?: CardSectionName;
  /** Provide all formatting here (compose strings, dates, etc.). */
  accessor?: (row: T) => any;
  value?: (row: T) => any;
  /** Optional icon name if you later render icons. */
  icon?: string;
  /** Tailwind class string, or a function to compute it per-row. */
  className?: string | ((row: T) => string);

  visible?: (row: T) => boolean;
  type?: 'text' | 'badge' | 'pair' | 'icons' | 'image';

  content?: CardSectionDef<T>[];
}