import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateNoteDto } from 'src/DTOs/notes/createNoteDto';
import { GetNoteDto } from 'src/DTOs/notes/getNoteDto';
import { UpdateNoteDto } from 'src/DTOs/notes/updateNoteDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class NotesService {

  private readonly path = 'Notes';

  constructor(private apiService: ApiService) { }

  getAllNotes(): Observable<GetNoteDto[]> {
    return this.apiService.get<GetNoteDto[]>(this.path);
  }

  getNotesByOrderId(orderId: number): Observable<GetNoteDto[]> {
    return this.apiService.get<GetNoteDto[]>(`${this.path}/by-order/${orderId}`);
  }

  getNoteById(noteId: number): Observable<GetNoteDto> {
    return this.apiService.getById<GetNoteDto>(this.path, noteId);
  }

  createNote(note: CreateNoteDto): Observable<number> {
    return this.apiService.post<number, CreateNoteDto>(this.path, note);
  }

  updateNote(noteId: number, note: UpdateNoteDto): Observable<void> {
    return this.apiService.put<void, UpdateNoteDto>(`${this.path}/${noteId}`, note);
  }

  deleteNote(noteId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${noteId}`);
  }
}
