import { DatePipe, NgFor, NgIf } from '@angular/common';
import { Component, Input } from '@angular/core';
import { GetNoteDto } from 'src/DTOs/notes/getNoteDto';

@Component({
  selector: 'app-order-notes-card',
  standalone: true,
  imports: [NgFor, NgIf, DatePipe],
  templateUrl: './order-notes-card.component.html',
  styleUrl: './order-notes-card.component.css',
})
export class OrderNotesCardComponent {
  @Input() notes: GetNoteDto[] = [];

  authorName(note: GetNoteDto): string {
    const u = note.createdBy;
    if (!u) return 'Unknown';
    return `${u.firstName} ${u.lastName}`.trim();
  }

  initials(note: GetNoteDto): string {
    const u = note.createdBy;
    if (!u) return '?';
    return `${u.firstName?.charAt(0) ?? ''}${u.lastName?.charAt(0) ?? ''}`.toUpperCase();
  }
}
