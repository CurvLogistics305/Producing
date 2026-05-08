import { CommonModule, DatePipe, NgFor, NgIf, NgTemplateOutlet } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges,
  TemplateRef,
} from '@angular/core';
import {
  Buckets,
  CardMeta,
  CardSectionDef,
  CardSectionName,
  CardVM,
  SectionItem,
} from '../../types/card.types';
import { EntityActionsConfig } from '../../types/entity-actions-config.types';
import { ChildRowConfig } from '../../types/child-row.types';

@Component({
  selector: 'app-entity-card',
  standalone: true,
  imports: [CommonModule, NgFor, NgIf, NgTemplateOutlet],
  templateUrl: './entity-card.component.html',
  styleUrls: ['./entity-card.component.css'],
  providers: [DatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EntityCardComponent<T extends Record<string, any>> implements OnChanges {
  defaultImage: string = 'assets/products/products.png';

  /** Data */
  @Input() items: T[] = [];

  /** Declarative sections */
  @Input() cardSections: CardSectionDef<T>[] = [];

  /** Optional: build audit/meta info for each item */
  @Input() metaBuilder?: (item: T) => CardMeta | null | undefined;

  /** Optional escape hatch */
  @Input() itemTemplate: TemplateRef<any> | null = null;

  /** Filter which items to render (e.g., parent-only) */
  @Input() includePredicate?: (item: T) => boolean;

  /** Card shell classes */
  @Input() cardClass = 'bg-white shadow rounded-lg p-4 hover:shadow-lg transition cursor-pointer';

  @Input() showHeaderContent = true;//control header sections
  @Input() titleAccessor?: (item: T) => string;//explicit title

  /** Expansion support */
  @Input() enableRowExpansion = false;
  @Input() expandedRows: Set<number | string> = new Set();
  @Input() childRowSelector?: (parent: T) => T[];

  @Input() childRowConfig?: ChildRowConfig<T>;

  /** Stable id for tracking/expansion */
  @Input() idSelector: (item: T) => number | string = (i: any) =>
    i?.orderId ?? i?.id ?? i?.key;

  /** Events */
  @Output() viewClicked = new EventEmitter<T>();
  @Output() editClicked = new EventEmitter<T>();
  @Output() cardClick = new EventEmitter<T>();

  @Input() actions: EntityActionsConfig = {};
  @Output() deleteClicked = new EventEmitter<T>();
  @Output() printClicked = new EventEmitter<T>();
  @Output() builderClicked = new EventEmitter<T>();

  /** View model */
  vms: CardVM<T>[] = [];

  private headerDefs: CardSectionDef<T>[] = [];

  constructor(private date: DatePipe) { }

  ngOnChanges(_changes: SimpleChanges) {
    this.recompute();
  }

  private recompute(): void {
    const buckets = this.bucketize(this.cardSections);
    this.headerDefs = buckets.header;

    const src = this.includePredicate ? this.items.filter(this.includePredicate) : this.items;

    this.vms = src.map((item) => {
      const id = this.idSelector(item);

      // Build sections
      const rawHeader = this.project(buckets.header, item);

      // Derive title + header content (no duplication)
      let childTitle = '';
      let header = rawHeader;

      if (this.titleAccessor) {
        childTitle = this.titleAccessor(item) ?? '';
      } else if (rawHeader.length) {
        const [first, ...rest] = rawHeader;
        const looksLikeTitle = !first.type || first.type === 'text';
        if (looksLikeTitle) {
          childTitle = first.text ?? '';
          header = rest; // remove the textual title from header content
        } else {
          childTitle = first.text ?? '';
        }
      }

      const kids = this.childRowSelector?.(item) ?? [];
      const hasChildren = !!this.enableRowExpansion && kids.length > 0;
      const expanded = this.expandedRows.has(id);

      const vm: CardVM<T> = {
        item,
        id,
        header,
        subheader: this.project(buckets.subheader, item),
        body: this.project(buckets.body, item),
        footer: this.project(buckets.footer, item),
        badge: this.project(buckets.badge, item),
        actions: this.project(buckets.actions, item),
        hasChildren,
        expanded,
        childTitle,
        childCount: kids.length,
        expandHint: kids.length ? `Expand to see ${kids.length} child${kids.length === 1 ? '' : 'ren'}` : '',
        children: [],
        meta: this.metaBuilder ? (this.metaBuilder(item) ?? null) : null,
      };

      if (hasChildren && expanded && this.childRowSelector) {
        vm.children = kids.map((c) => ({ item: c, title: this.titleFromHeader(c) }));
      }

      return vm;
    });
  }

  private titleFromHeader(item: T): string {
    const parts = this.headerDefs?.length ? this.project(this.headerDefs, item) : [];
    return parts.length ? parts[0].text : '';
  }

  private bucketize(defs: CardSectionDef<T>[]): Buckets<T> {
    const b: Buckets<T> = { header: [], subheader: [], body: [], footer: [], badge: [], actions: [] };

    for (const d of defs ?? []) {
      if (!d.section) continue; // ✅ skip nested or undefined-section defs
      b[d.section].push(d);
    }

    return b;
  }

  //V4
  private project(defs: CardSectionDef<T>[], item: T): SectionItem[] {
    const results: SectionItem[] = [];

    for (const def of defs ?? []) {
      // ⛔ visibility
      if (def.visible && !def.visible(item)) continue;

      // preserve label for template (pair etc.)
      const label =
        typeof def.label === 'function'
          ? def.label(item)
          : typeof def.label === 'string'
            ? def.label
            : undefined;

      // compute the value (right-hand side)
      let text: any = undefined;
      if (def.value) text = def.value(item);
      else if (def.accessor) text = def.accessor(item);
      else if (def.key) text = this.getByPath(item, def.key);
      else if (label && def.type !== 'pair') text = label; // fallback only for non-pair
      else text = '';

      const section: SectionItem = {
        text: text ?? '',
        label,                          // ✅ keep label
        cls: typeof def.className === 'function'
          ? def.className(item)
          : def.className,
        icon: def.icon,
        type: def.type,
      } as any;

      // ♻ nested content
      if (def.content?.length) {
        section['content'] = this.project(def.content, item);
      }

      results.push(section);
    }

    return results.filter(s => !!s.text || !!s['content']?.length);
  }

  private getByPath(obj: any, path?: string) {
    if (!path) return undefined;
    return path.split('.').reduce((acc, k) => (acc == null ? acc : acc[k]), obj);
  }

  trackVm = (_: number, vm: CardVM<T>) => vm.id;

  onShellClick(vm: CardVM<T>) {
    this.cardClick.emit(vm.item);
  }

  onView(vm: CardVM<T>, ev?: Event) {
    ev?.stopPropagation();
    this.viewClicked.emit(vm.item);
  }

  onEdit(row: T, event?: Event) {
    if (event) event.stopPropagation();
    this.editClicked.emit(row);
  }

  toggle(vm: CardVM<T>, ev?: Event) {
    ev?.stopPropagation();
    if (!this.enableRowExpansion) return;

    if (this.expandedRows.has(vm.id)) {
      this.expandedRows.delete(vm.id);
      vm.expanded = false;
      vm.children = [];
    } else {
      this.expandedRows.add(vm.id);
      vm.expanded = true;
      const kids = this.childRowSelector?.(vm.item) ?? [];
      vm.children = kids.map((c) => ({ item: c, title: this.titleFromHeader(c) }));
      vm.childCount = kids.length;
      vm.expandHint = kids.length
        ? `Expand to see ${kids.length} child${kids.length === 1 ? '' : 'ren'}`
        : '';
    }
  }

  /** Common helpers */
  isMinDate(v: any): boolean {
    if (!v) return true;
    const d = typeof v === 'string' ? v : (v as Date).toISOString?.() ?? String(v);
    return d.startsWith('0001') || d.startsWith('0000');
  }

  format(v: any, fmt: string = 'MMM d, y, h:mm a'): string {
    return this.date.transform(v, fmt) ?? '';
  }

  getImageUrl(url?: string): string {
    if (!url) return this.defaultImage;
    return url.startsWith('http') ? url : `${url}`;
  }

  onImageError(event: Event): void {
    const img = event.target as HTMLImageElement;
    img.src = this.defaultImage;
  }
}

//V3
// private project(defs: CardSectionDef<T>[], item: T): SectionItem[] {
//   const results: SectionItem[] = [];

//   for (const def of defs ?? []) {
//     // ⛔ skip invisible ones
//     if (def.visible && !def.visible(item)) continue;

//     // 🧠 determine the displayed text
//     let text = '';
//     if (typeof def.label === 'function') text = def.label(item);
//     else if (def.value) text = def.value(item);
//     else if (def.accessor) text = def.accessor(item);
//     else if (typeof def.label === 'string') text = def.label;
//     else if (def.key) text = this.getByPath(item, def.key);

//     // ⚙️ build the base section
//     const section: SectionItem = {
//       text: text ?? '',
//       cls:
//         typeof def.className === 'function'
//           ? def.className(item)
//           : def.className,
//       icon: def.icon,
//       type: def.type // <-- add type for template ngSwitch
//     } as any;

//     // ♻️ recursively include nested content
//     if (def.content?.length) {
//       section['content'] = this.project(def.content, item);
//     }

//     results.push(section);
//   }

//   return results.filter((s) => !!s.text || !!s['content']?.length);
// }

//OLD
// private recompute(): void {
//   const buckets = this.bucketize(this.cardSections);
//   this.headerDefs = buckets.header; // cache for title computation

//   const src = this.includePredicate ? this.items.filter(this.includePredicate) : this.items;

//   this.vms = src.map((item) => {
//     const id = this.idSelector(item);

//     const header = this.project(buckets.header, item);
//     const kids = this.childRowSelector?.(item) ?? [];
//     const hasChildren = !!this.enableRowExpansion && kids.length > 0;
//     const expanded = this.expandedRows.has(id);

//     const vm: CardVM<T> = {
//       item,
//       id,
//       header,
//       subheader: this.project(buckets.subheader, item),
//       body: this.project(buckets.body, item),
//       footer: this.project(buckets.footer, item),
//       badge: this.project(buckets.badge, item),
//       actions: this.project(buckets.actions, item),
//       hasChildren,
//       expanded,
//       childTitle: header.length ? header[0].text : '',
//       childCount: kids.length,
//       expandHint: kids.length ? `Expand to see ${kids.length} child${kids.length === 1 ? '' : 'ren'}` : '',
//       children: [],
//       meta: this.metaBuilder ? (this.metaBuilder(item) ?? null) : null,
//     };

//     // If already expanded, precompute children titles now (keeps template clean)
//     if (hasChildren && expanded && this.childRowSelector) {
//       vm.children = kids.map((c) => ({ item: c, title: this.titleFromHeader(c) }));
//     }

//     return vm;
//   });
// }

// private buildVms() {
//   this.vms = (this.items || []).map((item: T): CardVM<T> => {
//     const vm: CardVM<T> = {
//       item,
//       id: this.idSelector(item),
//       header: this.sectionMap.header.map((s: CardSectionDef<T>) => ({
//         text: this.valueOf(s, item),
//         icon: s.icon,
//         cls: this.classOf(s, item),
//       })),
//       subheader: this.sectionMap.subheader.map((s: CardSectionDef<T>) => ({
//         text: this.valueOf(s, item),
//         icon: s.icon,
//         cls: this.classOf(s, item),
//       })),
//       badge: this.sectionMap.badge.map((s: CardSectionDef<T>) => ({
//         text: this.valueOf(s, item),
//         icon: s.icon,
//         cls: this.classOf(s, item),
//       })),
//       body: this.sectionMap.body.map((s: CardSectionDef<T>) => ({
//         text: this.valueOf(s, item),
//         icon: s.icon,
//         cls: this.classOf(s, item),
//       })),
//       footer: this.sectionMap.footer.map((s: CardSectionDef<T>) => ({
//         text: this.valueOf(s, item),
//         icon: s.icon,
//         cls: this.classOf(s, item),
//       })),
//       actions: this.sectionMap.actions.map((s: CardSectionDef<T>) => ({
//         text: s.label ?? this.valueOf(s, item),
//         icon: s.icon,
//         cls: this.classOf(s, item),
//       })),
//       hasChildren: this.hasChildren(item),
//       expanded: this.isExpanded(item),
//       childTitle: this.sectionsHeader.length ? (this.valueOf(this.sectionsHeader[0], item) ?? '') : '',
//       childCount: this.hasChildren(item) ? (this.childRowSelector?.(item)?.length || 0) : 0,
//       expandHint: 'Expand to see children',
//       children: this.hasChildren(item)
//         ? (this.childRowSelector?.(item) || []).map((c: T) => ({
//           item: c,
//           title: this.sectionsHeader.length ? (this.valueOf(this.sectionsHeader[0], c) ?? '') : '',
//         }))
//         : [],
//       meta: this.metaBuilder ? (this.metaBuilder(item) ?? null) : null, // NEW
//     };

//     return vm;
//   });
// }

//V1
// private project(defs: CardSectionDef<T>[], item: T): SectionItem[] {
//   return (defs ?? [])
//     .map((d) => {
//       const val = d.accessor ? d.accessor(item) : this.getByPath(item, d.key);
//       const text = val == null ? '' : String(val);
//       const cls = typeof d.className === 'function' ? d.className(item) : d.className;
//       return { text, cls, icon: d.icon };
//     })
//     .filter((s) => s.text !== '');
// }

//V2
// private project(defs: CardSectionDef<T>[], item: T): SectionItem[] {
//   return (defs ?? []).map((d) => {
//     const val = d.accessor ? d.accessor(item) : this.getByPath(item, d.key);
//     const text = val == null ? '' : String(val);
//     const cls = typeof d.className === 'function' ? d.className(item) : d.className;
//     const icon = d.icon;

//     // 👇 project nested content recursively
//     const content = d.content ? this.project(d.content, item) : undefined;

//     return { text, cls, icon, content } as any; // SectionItem extended dynamically
//   });
// }