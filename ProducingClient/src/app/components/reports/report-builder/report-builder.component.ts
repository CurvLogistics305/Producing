import { CommonModule } from '@angular/common';
import { Component, HostListener, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { FilterDef, FilterOperator, ReportQueryDefinition, ReportResultDto, SelectDef } from 'src/DTOs/reports/reportContracts/report-definition.model';
import { TABLE_SCHEMAS, TableSchema } from 'src/DTOs/reports/reportContracts/report-metadata';
import { ReportVersionService } from 'src/services/components/reports/report-version.service';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-report-builder',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './report-builder.component.html',
  styleUrl: './report-builder.component.css'
})
export class ReportBuilderComponent {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private userService = inject(UserService);
  private reportVersionService = inject(ReportVersionService);
  private toastr = inject(ToastrService);

  readonly navigator = window.navigator;

  tableSchemas = TABLE_SCHEMAS;
  selectedTable?: TableSchema | null;

  // Smart join + selection helpers
  suggestedJoins: {
    table: string;
    type: string;
    on: string;
    hint?: string;
    selected: boolean;
    parent?: string;
  }[] = [];

  //State Tracking
  reportId!: number;
  isSaving = false;
  isPreviewing = false;
  isFiltering = false;
  hasVersion = false; // true if at least one saved version exists
  isSaved = false; // true if current definition matches last saved
  currentVersionNumber?: number;

  previewResult?: ReportResultDto;
  datasetId?: string;

  // --- new grouped selection helpers ---
  baseTableColumns: any[] = [];
  relatedGroups: any[] = [];
  computedFields: any[] = [];
  selectedColumnsCount = 0;

  definition: ReportQueryDefinition = {
    from: '',
    joins: [],
    select: [],
    where: [],
    groupBy: [],
    orderBy: []
  };

  ngOnInit() {
    this.reportId = Number(this.route.snapshot.paramMap.get('reportId'));

    this.reportVersionService.getByReportId(this.reportId).subscribe({
      next: (versions) => {
        if (versions.length) {
          const latest = versions.sort((a, b) => b.reportVersionId - a.reportVersionId)[0];
          this.definition = JSON.parse(latest.definitionSnapshotJson);

          this.currentVersionNumber = latest.versionNumber;
          this.hasVersion = true;
          this.isSaved = true;

          if (this.definition?.from) this.onTableChange();
          this.rehydrateAliasSelections();
        } else {
          this.definition = this.getEmptyDefinition();
          this.selectedTable = null;
          this.hasVersion = false;
          this.isSaved = false;

          //Store Changes of Progress 
          this.autoSave();
        }
      },
      error: (err) => console.error('Failed to load report versions:', err)
    });
  }

  // ----------------------------------------------------------
  // SIMPLE MODE COLUMN SELECTION
  // ----------------------------------------------------------

  private rehydrateAliasSelections() {
    if (!this.definition.select?.length) return;

    for (const sel of this.definition.select) {
      const [tableName, columnName] = sel.expr.split('.');
      const table = this.tableSchemas.find(t => t.name === tableName);
      const col = table?.columns?.find(c => c.name === columnName);
      if (!table || !col) continue;

      const group = this.tableSchemas.find(g => g.name === tableName);
      const uiColumn = group?.columns?.find(
        c => c.name === columnName || c.displayName === columnName
      );
      if (uiColumn) {
        (uiColumn as any).selected = true;
        (uiColumn as any).alias = sel.alias;
      }
    }
  }

  onTableChange() {
    this.selectedTable = this.tableSchemas.find(
      (t) => t.name === this.definition.from
    );
    this.definition.joins = [];
    this.suggestedJoins = [];

    if (!this.selectedTable) return;

    // Base columns
    this.baseTableColumns = (this.selectedTable.columns || []).map((col) => {
      const fullName = col.name.includes('.') ? col.name : `${this.selectedTable!.name}.${col.name}`;
      return {
        name: fullName,
        displayName: col.displayName || col.name,
        type: col.type,
        selected: this.definition.select.some((s) => s.expr === fullName),
      };
    });

    // Related groups (joins)
    this.relatedGroups = (this.selectedTable.joins || []).map((j) => {
      const related = this.tableSchemas.find((t) => t.name === j.table);
      return {
        name: j.table,
        displayName: related?.displayName || j.table,
        hint: j.hint,
        columns: (related?.columns || []).map((col) => {
          const fullName = col.name.includes('.') ? col.name : `${j.table}.${col.name}`;
          return {
            name: fullName,
            displayName: col.displayName || col.name,
            type: col.type,
            selected: this.definition.select.some((s) => s.expr === fullName),
          };
        }),
      };
    });

    // Computed
    this.computedFields = (this.selectedTable.computed || []).map((c) => ({
      name: c.name,
      expr: c.expression,
      displayName: c.name,
      description: c.description,
      selected: this.definition.select.some((s) => s.expr === c.expression),
    }));

    this.updateSelectedCount();
  }

  onTableChangeOLD() {
    this.selectedTable = this.tableSchemas.find(
      (t) => t.name === this.definition.from
    );
    this.definition.joins = [];
    this.suggestedJoins = [];

    if (!this.selectedTable) return;

    // Base columns
    this.baseTableColumns = (this.selectedTable.columns || []).map((col) => ({
      name: `${this.selectedTable!.name}.${col.name}`,
      displayName: col.displayName || col.name,
      type: col.type,
      selected: this.definition.select.some(
        (s) => s.expr === `${this.selectedTable!.name}.${col.name}`
      )
    }));

    // Related groups (joins)
    this.relatedGroups = (this.selectedTable.joins || []).map((j) => {
      const related = this.tableSchemas.find((t) => t.name === j.table);
      return {
        name: j.table,
        displayName: related?.displayName || j.table,
        hint: j.hint,
        columns: (related?.columns || []).map((col) => ({
          name: `${j.table}.${col.name}`,
          displayName: col.displayName || col.name,
          type: col.type,
          selected: this.definition.select.some(
            (s) => s.expr === `${j.table}.${col.name}`
          ),
        })),
      };
    });

    // Computed
    this.computedFields = (this.selectedTable.computed || []).map((c) => ({
      name: c.name,
      expr: c.expression,
      displayName: c.name,
      description: c.description,
      selected: this.definition.select.some((s) => s.expr === c.expression),
    }));

    this.updateSelectedCount();
  }

  onColumnToggle(tableName: string, col: any) {
    // Prevent double-prefixing like Orders.Orders.CreatedById
    const expr = this.normalizeExpr(tableName, col.name);
    const alias = col.alias?.trim() || col.displayName || col.name;

    if (col.selected) {
      // Avoid duplicates
      if (!this.definition.select.some((s) => s.expr === expr)) {
        this.definition.select.push({
          expr,
          alias,
          format: undefined
        });
      }

      // Auto-add join if column comes from a related table
      if (tableName !== this.selectedTable?.name) {
        const joinMeta = this.selectedTable?.joins?.find(
          (j) => j.table === tableName
        );
        if (joinMeta && !this.definition.joins.some((j) => j.table === tableName)) {
          this.definition.joins.push({
            table: joinMeta.table,
            type: joinMeta.type || 'LEFT',
            on: joinMeta.on
          });
        }
      }
    } else {
      // Remove deselected column
      this.definition.select = this.definition.select.filter(
        (s) => s.expr !== expr
      );
    }

    this.updateSelectedCount?.();
    this.isSaved = false;
    this.autoSave();
  }

  //HELPER
  private normalizeExpr(table: string, colName: string): string {
    // Remove accidental duplicate prefixes like Orders.Orders.
    let expr = colName;
    if (!expr.startsWith(`${table}.`)) {
      expr = `${table}.${expr}`;
    }
    // Replace Orders.Orders. → Orders.
    expr = expr.replace(new RegExp(`^(${table})\\.\\1\\.`), '$1.');
    return expr;
  }

  onColumnToggleOLD(tableName: string, col: any) {
    // const expr = `${tableName}.${col.name}`;
    // const expr = col.name.includes('.') ? col.name : `${tableName}.${col.name}`;
    const expr = col.name.replace(/^(\w+)\.\1\./, '$1.');
    const alias = col.alias?.trim() || col.displayName || col.name;

    if (col.selected) {
      // Avoid duplicates
      if (!this.definition.select.some((s) => s.expr === expr)) {
        this.definition.select.push({
          expr,
          alias,
          format: undefined
        });
      }

      // Auto-add join if column comes from a related table
      if (tableName !== this.selectedTable?.name) {
        const joinMeta = this.selectedTable?.joins?.find(
          (j) => j.table === tableName
        );
        if (joinMeta && !this.definition.joins.some((j) => j.table === tableName)) {
          this.definition.joins.push({
            table: joinMeta.table,
            type: joinMeta.type || 'LEFT',
            on: joinMeta.on
          });
        }
      }
    } else {
      // Remove deselected column
      this.definition.select = this.definition.select.filter(
        (s) => s.expr !== expr
      );
    }

    this.updateSelectedCount?.(); // Keep your count logic if you had it
    this.isSaved = false;

    //Store Changes of Progress 
    this.autoSave();
  }

  onAliasChange(tableName: string, col: any) {
    const expr = `${tableName}.${col.name}`;
    const match = this.definition.select.find((s) => s.expr === expr);

    if (match) match.alias = col.alias?.trim() || col.displayName || col.name;
  }

  onComputedToggle(comp: any) {
    if (comp.selected) {
      if (!this.definition.select.some((s) => s.expr === comp.expr)) {
        this.definition.select.push({ expr: comp.expr, alias: comp.displayName });
      }
    } else {
      this.definition.select = this.definition.select.filter(
        (s) => s.expr !== comp.expr
      );
    }
    this.updateSelectedCount();
  }

  private updateSelectedCount() {
    this.selectedColumnsCount = this.definition.select.length;
  }

  // ----------------------------------------------------------
  // EXISTING LOGIC BELOW (unchanged)
  // ----------------------------------------------------------
  getAvailableOperators(field: string): string[] {
    const type = this.getInputType(field);
    switch (type) {
      case 'date': return ['=', 'between', '>=', '<='];
      case 'number': return ['=', '>', '<', '>=', '<=', 'between'];
      default: return ['=', '!=', 'like', 'in'];
    }
  }

  getInputPlaceholder(field: string, op: string): string {
    if (op === 'like') return 'e.g. contains "Smith"';
    if (op === 'between') return 'Enter range values';
    if (op === 'in') return 'e.g. 1,2,3 or A,B,C';
    if (field.toLowerCase().includes('date')) return 'Select date';
    return 'Enter value';
  }

  getInputType(field: string): string {
    const colMeta = this.tableSchemas
      .flatMap(t => (t.columns || []))
      .find(c => c.name === field || (c as any).displayName === field);

    if (colMeta?.type) {
      const type = colMeta.type.toLowerCase();

      if (type.includes('date') || type.includes('time')) return 'date';

      if (type.includes('int') || type.includes('decimal') || type.includes('numeric') || type.includes('float'))
        return 'number';

      return 'text';
    }

    // fallback
    const lower = field.toLowerCase();

    if (lower.includes('date')) return 'date';

    if (lower.includes('amount') || lower.includes('price') || lower.includes('qty') || lower.includes('total'))
      return 'number';

    return 'text';
  }

  addWhere() {
    this.definition.where.push({ field: '', op: '=', value: '' });
  }

  onOperatorChange(filter: FilterDef) {
    if (filter.op === 'between') {
      filter.value = { from: '', to: '' };
    } else if (filter.op === 'in') {
      filter.value = '';
    } else {
      filter.value = '';
    }
  }

  removeWhere(i: number) {
    this.definition.where.splice(i, 1);
  }

  applyFilters() {
    if (!this.datasetId) {
      this.toastr.warning('Please preview a report before applying filters.');
      return;
    }

    if (!this.definition.where?.length) {
      this.toastr.info('No filters to apply.');
      return;
    }

    // Normalize filters before sending
    const filters = this.definition.where.map(f => {
      const field = f.field?.trim() || '';
      const op = (f.op?.trim()?.toLowerCase() || '=') as FilterOperator;

      let value: any = f.value;

      // Handle BETWEEN: { from, to }
      if (op === 'between' && f.value && typeof f.value === 'object') {
        value = {
          from: f.value.from ?? null,
          to: f.value.to ?? null
        };
      }

      // Handle IN: comma-separated → array
      if (op === 'in' && typeof f.value === 'string') {
        value = f.value
          .split(',')
          .map(v => v.trim())
          .filter(v => v.length > 0);
      }

      // Handle LIKE: wrap wildcards automatically if not present
      if (op === 'like' && typeof f.value === 'string' && !f.value.includes('%')) {
        value = f.value.trim();
      }

      // Normalize non-object values
      if (typeof value === 'string' && !value.length) value = null;

      return { field, op, value };
    });

    this.isFiltering = true;
    const userId = this.userService.currentUserValue?.userId!;

    this.reportVersionService.applyFilters(userId, this.datasetId, filters).subscribe({
      next: res => {
        this.isFiltering = false;
        this.previewResult = res;
        this.toastr.success('Filters applied successfully!');
      },
      error: err => {
        this.isFiltering = false;
        console.error(err);
        this.toastr.error('Failed to apply filters.');
      }
    });
  }

  /** JOIN TYPE CHANGE */
  onJoinTypeChange(join: any, event: Event) {
    const newType = (event.target as HTMLSelectElement).value;
    join.type = newType as 'INNER' | 'LEFT';
    const existing = this.definition.joins.find(j => j.table === join.table);
    if (existing) existing.type = join.type;
  }

  /** JOIN TOGGLE (smart joins) */
  toggleJoinSuggestion(join: any) {
    join.selected = !join.selected;

    if (join.selected) {
      this.definition.joins.push({
        type: join.type as 'INNER' | 'LEFT',
        table: join.table,
        on: join.on
      });

      // Automatically suggest its children
      this.loadNestedSuggestions(join.table);
    } else {
      this.definition.joins = this.definition.joins.filter(
        (j) => j.table !== join.table
      );
    }
  }

  loadNestedSuggestions(baseTable: string) {
    const schema = this.tableSchemas.find(t => t.name === baseTable);
    if (!schema?.joins) return;

    const newSuggestions = schema.joins
      .filter(j => !this.suggestedJoins.some(s => s.table === j.table))
      .map(j => ({
        table: j.table,
        type: j.type ?? 'LEFT',
        on: j.on,
        hint: j.hint,
        selected: false,
        parent: baseTable
      }));

    this.suggestedJoins.push(...newSuggestions);
  }

  /** ORDER MANAGEMENT */
  addOrder() {
    this.definition.orderBy.push({ field: null as any, dir: 'ASC' });
  }

  removeOrder(i: number) {
    this.definition.orderBy.splice(i, 1);
  }

  getOrderableColumns(): string[] {
    const cols: string[] = [];

    // Always include base table columns
    if (this.selectedTable) {
      cols.push(...this.selectedTable.columns.map(c => c.name));
    }

    // Add joined table columns (if any)
    for (const join of this.definition.joins || []) {
      const joinedSchema = this.tableSchemas.find(t => t.name === join.table);
      if (joinedSchema) {
        cols.push(...joinedSchema.columns.map(c => `${join.table}.${c.name}`));
      }
    }

    // Add any computed or selected aliases too
    if (this.definition.select?.length) {
      cols.push(...this.definition.select.map(s => s.alias || s.expr));
    }

    // Remove duplicates
    return [...new Set(cols)];
  }

  copySql() {
    navigator.clipboard.writeText(this.previewSql());
    this.toastr.info('Copied SQL to clipboard!');
  }

  previewSql(): string {
    if (!this.definition.from) return '';

    const usedAliases = new Set<string>();

    // ===== SELECT CLAUSE =====
    const cols = this.definition.select
      .map(c => {
        if (!c.expr?.trim()) return null;

        let alias = c.alias?.trim();

        // Fallback if user didn’t set alias
        if (!alias) {
          const parts = c.expr.split('.');
          if (parts.length > 1) {
            alias = `${parts[0]}_${parts[1]}`; // e.g. Customers_Name
          } else {
            alias = parts[0]; // e.g. OrderId
          }
        }

        // Handle duplicate aliases
        let finalAlias = alias;
        let counter = 2;
        while (usedAliases.has(finalAlias)) {
          finalAlias = `${alias}_${counter++}`;
        }

        usedAliases.add(finalAlias);
        return `${c.expr} AS [${finalAlias}]`;
      })
      .filter(Boolean)
      .join(', ');

    // ===== JOIN CLAUSE =====
    const joins = this.definition.joins
      .map(j => ` ${j.type} JOIN ${j.table} ON ${j.on}`)
      .join('');

    // ===== WHERE CLAUSE =====
    const whereClauses = this.definition.where
      ?.filter(w => w.field && w.op)
      .map(w => {
        if (w.op === 'between') {
          return `${w.field} BETWEEN '${w.value.from}' AND '${w.value.to}'`;
        }
        if (w.op === 'in') {
          const values = w.value
            .split(',')
            .map((v: string) => `'${v.trim()}'`)
            .join(', ');
          return `${w.field} IN (${values})`;
        }
        if (w.op === 'like') {
          return `${w.field} LIKE '%${w.value}%'`;
        }
        return `${w.field} ${w.op} '${w.value}'`;
      })
      .join(' AND ') || '';

    const where = whereClauses ? ` WHERE ${whereClauses}` : '';

    // ===== ORDER BY CLAUSE =====
    const orderBy = this.definition.orderBy.length
      ? ' ORDER BY ' +
      this.definition.orderBy
        .filter(o => o.field)
        .map(o => `${o.field} ${o.dir}`)
        .join(', ')
      : '';

    // ===== FINAL STRING =====
    return `SELECT ${cols || '*'} FROM ${this.definition.from}${joins}${where}${orderBy}`;
  }

  preview() {
    if (!this.definition.from?.trim()) {
      this.toastr.warning('Please specify a FROM table.');
      return;
    }

    if (!this.hasVersion) {
      if (confirm('You need to save this report before previewing. Save now?')) {
        this.saveVersion(true, () => this.executePreview());
      }
      return;
    }

    this.executePreview();
  }

  private executePreview() {
    //Force a new SQL build instead of reusing cached dataset
    this.datasetId = undefined;

    this.isPreviewing = true;
    const userId = this.userService.currentUserValue?.userId!;

    // 🧹 Clean duplicate prefixes before preview
    this.definition.select = this.definition.select.map(s => ({
      ...s,
      expr: s.expr.replace(/(\w+)\.\1\./, '$1.')
    }));

    this.reportVersionService.previewDefinition(this.reportId, this.definition, userId)
      .subscribe({
        next: (res) => {
          this.isPreviewing = false;
          this.previewResult = res;

          this.datasetId = res.fileId; //Dataset gets cached at this step

          this.isSaved = true;          // successful preview = synced
          this.toastr.success('Preview updated!');
        },
        error: (err) => {
          this.isPreviewing = false;
          console.error(err);
          this.toastr.error('Failed to preview report.');
        }
      });
  }

  saveVersion(isDraft = false, callback?: () => void) {
    if (!this.definition.from?.trim()) {
      this.toastr.warning('Please specify a FROM table.');
      return;
    }

    // 🧹 Clean duplicate prefixes before saving
    this.definition.select = this.definition.select.map(s => ({
      ...s,
      expr: s.expr.replace(/(\w+)\.\1\./, '$1.')
    }));

    this.isSaving = true;
    this.toastr.info('Saving version...');
    const userId = this.userService.currentUserValue?.userId!;

    this.reportVersionService
      .createFromDefinition(this.reportId, this.definition, userId)
      .subscribe({
        next: (created) => {
          this.isSaving = false;
          this.hasVersion = true;
          this.isSaved = true;
          this.currentVersionNumber = created.versionNumber;
          this.toastr.success(
            isDraft
              ? 'Draft saved automatically.'
              : `Version ${created.versionNumber} saved successfully!`
          );
          callback?.();

          this.preview();
        },
        error: (err) => {
          this.isSaving = false;
          console.error(err);
          this.toastr.error('Failed to save report version.');
        }
      });
  }

  //Reset
  clearQuery(keepTable: boolean = true) {
    // Optionally preserve the selected table
    const preservedTable = keepTable ? this.definition.from : '';

    // Reset the entire query definition
    this.definition = {
      from: preservedTable,
      joins: [],
      select: [],
      where: [],
      groupBy: [],
      orderBy: []
    };

    // Reset UI state
    this.previewResult = undefined;
    this.datasetId = undefined;
    this.isPreviewing = false;
    this.isFiltering = false;
    this.isSaving = false;

    // Reset all checkboxes
    this.baseTableColumns = this.baseTableColumns.map(col => ({ ...col, selected: false }));
    this.relatedGroups = this.relatedGroups.map(g => ({
      ...g,
      columns: g.columns.map((c: any) => ({ ...c, selected: false }))
    }));
    this.computedFields = this.computedFields.map(f => ({ ...f, selected: false }));

    // Optionally rebuild schema if keeping the table
    if (preservedTable) {
      this.onTableChange();
    }

    this.updateSelectedCount();
    this.toastr.info('Query cleared.');
    this.isSaved = false;

    //Store Changes of Progress 
    this.autoSave();
  }

  getEmptyDefinition(): ReportQueryDefinition {
    return { from: '', joins: [], select: [], where: [], groupBy: [], orderBy: [] };
  }

  @HostListener('window:beforeunload', ['$event'])
  handleUnload($event: any) {
    if (!this.isSaved) {
      $event.returnValue = true; // triggers native confirm dialog
    }
  }

  //Silent Protection -> store user progress of version changes
  private saveTimer: any;

  private autoSave() {
    clearTimeout(this.saveTimer);

    this.saveTimer = setTimeout(() => {
      if (!this.isSaved && this.hasVersion) {
        console.log('Auto-saving draft...');
        this.saveVersion(true);
      }
    }, 3000);
  }
}