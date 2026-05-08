import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { CreateNoteDto } from 'src/DTOs/notes/createNoteDto';
import { GetNoteDto } from 'src/DTOs/notes/getNoteDto';
import { UpdateNoteDto } from 'src/DTOs/notes/updateNoteDto';
import { NotesService } from 'src/services/components/notes/notes.service';
import { UserService } from 'src/services/shared/user.service';
import { ToastrService } from 'ngx-toastr';
import { DeleteConfirmationComponent } from 'src/app/components/shared/modals/delete-confirmation/delete-confirmation.component';

@Component({
  selector: 'app-order-notes',
  standalone: true,
  imports: [CommonModule, FormsModule, MatDialogModule],
  templateUrl: './order-notes.component.html',
  styleUrl: './order-notes.component.css'
})
export class OrderNotesComponent implements OnInit {
  @Input() mode: 'create' | 'edit' = 'create';
  @Input() orderId?: number;

  @Output() notesChange = new EventEmitter<CreateNoteDto[]>();

  // Create mode
  draftNotes: CreateNoteDto[] = [];
  newNoteContent = '';
  editingDraftIndex: number | null = null;
  editingDraftContent = '';

  // Edit mode
  liveNotes: GetNoteDto[] = [];
  editingNoteId: number | null = null;
  editingContent = '';

  get currentUserId(): string {
    return this.userService.currentUserValue?.userId ?? '';
  }

  constructor(
    private notesService: NotesService,
    private userService: UserService,
    private dialog: MatDialog,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    if (this.mode === 'edit' && this.orderId) {
      this.loadNotes();
    }
  }

  private loadNotes(): void {
    this.notesService.getNotesByOrderId(this.orderId!).subscribe({
      next: notes => { this.liveNotes = notes; },
      error: err => console.error('Failed to load notes', err)
    });
  }

  // === CREATE MODE ===

  addDraftNote(): void {
    const content = this.newNoteContent.trim();
    if (!content) return;

    const note: CreateNoteDto = {
      content,
      createdById: this.currentUserId,
      orderId: 0 // set server-side after order creation
    };

    this.draftNotes.push(note);
    this.newNoteContent = '';
    this.notesChange.emit([...this.draftNotes]);
  }

  removeDraftNote(index: number): void {
    this.draftNotes.splice(index, 1);
    if (this.editingDraftIndex === index) {
      this.editingDraftIndex = null;
      this.editingDraftContent = '';
    }
    this.notesChange.emit([...this.draftNotes]);
  }

  startEditDraft(index: number): void {
    this.editingDraftIndex = index;
    this.editingDraftContent = this.draftNotes[index].content;
  }

  saveDraftEdit(): void {
    const content = this.editingDraftContent.trim();
    if (!content || this.editingDraftIndex === null) return;
    this.draftNotes[this.editingDraftIndex].content = content;
    this.editingDraftIndex = null;
    this.editingDraftContent = '';
    this.notesChange.emit([...this.draftNotes]);
  }

  cancelDraftEdit(): void {
    this.editingDraftIndex = null;
    this.editingDraftContent = '';
  }

  // === EDIT MODE ===

  isOwnNote(note: GetNoteDto): boolean {
    return note.createdById === this.currentUserId;
  }

  startEditNote(note: GetNoteDto): void {
    this.editingNoteId = note.noteId;
    this.editingContent = note.content;
  }

  cancelEdit(): void {
    this.editingNoteId = null;
    this.editingContent = '';
  }

  saveEdit(note: GetNoteDto): void {
    const content = this.editingContent.trim();
    if (!content) return;

    const dto: UpdateNoteDto = { content };
    this.notesService.updateNote(note.noteId, dto).subscribe({
      next: () => {
        note.content = content;
        this.editingNoteId = null;
        this.editingContent = '';
        this.toastr.success('Note updated');
      },
      error: err => {
        console.error('Failed to update note', err);
        this.toastr.error('Failed to update note');
      }
    });
  }

  deleteNote(note: GetNoteDto): void {
    const ref = this.dialog.open(DeleteConfirmationComponent, {
      data: { entityType: 'Note', entityName: `"${note.content.substring(0, 40)}${note.content.length > 40 ? '…' : ''}"` }
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;

      this.notesService.deleteNote(note.noteId).subscribe({
        next: () => {
          this.liveNotes = this.liveNotes.filter(n => n.noteId !== note.noteId);
          this.toastr.success('Note deleted');
        },
        error: err => {
          console.error('Failed to delete note', err);
          this.toastr.error('Failed to delete note');
        }
      });
    });
  }

  addLiveNote(): void {
    const content = this.newNoteContent.trim();
    if (!content) return;

    const dto: CreateNoteDto = {
      content,
      createdById: this.currentUserId,
      orderId: this.orderId!
    };

    this.notesService.createNote(dto).subscribe({
      next: () => {
        this.newNoteContent = '';
        this.loadNotes();
        this.toastr.success('Note added');
      },
      error: err => {
        console.error('Failed to create note', err);
        this.toastr.error('Failed to add note');
      }
    });
  }
}
