import { CommonModule, NgFor, NgIf, SlicePipe } from '@angular/common';
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { AppFile } from 'src/models/global/appFile';

//DELETE COMPONENT WHEN READY
@Component({
  selector: 'app-documents-table',
  templateUrl: './documents-table.component.html',
  styleUrls: ['./documents-table.component.css'],
  standalone: true,
  imports: [NgIf, NgFor, SlicePipe, CommonModule],
})
export class DocumentsTableComponent {
  currentPage: number = 1;
  itemsPerPage: number = 10;
  @Input() documents: Array<{
    id: number;
    title: string;
    userId: string;
    files: AppFile[];
  }> = [];

  @Input() isLoading: boolean = false;

  @Output() viewFile = new EventEmitter<AppFile>();
  @Output() deleteFile = new EventEmitter<AppFile>();

  @Input() sortField: string = '';
  @Input() sortDirection: 'asc' | 'desc' = 'asc';
  @Output() sortChange = new EventEmitter<{
    field: string;
    direction: 'asc' | 'desc';
  }>();

  onSort(field: string): void {
    if (this.sortField === field) {
      this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
    } else {
      this.sortField = field;
      this.sortDirection = 'asc';
    }
    this.sortChange.emit({
      field: this.sortField,
      direction: this.sortDirection,
    });
  }

  onView(file: AppFile): void {
    this.viewFile.emit(file);
  }

  onDelete(file: AppFile): void {
    this.deleteFile.emit(file);
  }

  get totalPages(): number {
    return Math.ceil(this.documents.length / this.itemsPerPage);
  }

  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
    }
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }
  getEndIndex(): number {
    return Math.min(
      this.currentPage * this.itemsPerPage,
      this.documents.length
    );
  }
}
