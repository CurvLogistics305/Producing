import { Injectable } from '@angular/core';
import { BehaviorSubject, map, Observable } from 'rxjs';
import { CreateContactInfoDto } from 'src/DTOs/contacts/contactInfo/createContactInfoDto';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { ContactInfoQueryParameters } from 'src/DTOs/contacts/contactInfo/queryParameters/contactInfoQueryParameters';
import { UpdateContactInfoDto } from 'src/DTOs/contacts/contactInfo/updateContactInfoDto';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root',
})
export class ContactInfoService {
  private readonly path = 'ContactInfos';
  private contactInfosSubject = new BehaviorSubject<GetContactInfoDto[] | null>(null);
  public contactInfos$ = this.contactInfosSubject.asObservable();

  constructor(private apiService: ApiService) { }

  private fetchContactInfos(): Observable<GetContactInfoDto[]> {
    return this.apiService.get<GetContactInfoDto[]>(this.path);
  }

  loadContactInfos(): void {
    if (!this.contactInfosSubject.value) {
      this.fetchContactInfos().subscribe({
        next: (data) => this.contactInfosSubject.next(data),
        error: () => console.error('Failed to load locations')
      });
    }
  }

  refreshContactInfos(): void {
    this.fetchContactInfos().subscribe({
      next: (data) => this.contactInfosSubject.next(data),
      error: () => console.error('Failed to refresh contact infos')
    });
  }

  getPagedContactInfos(params: ContactInfoQueryParameters): Observable<PaginatedResult<GetContactInfoDto>> {
    return this.apiService.get<PaginatedResult<GetContactInfoDto>>(
      `${this.path}/paged`,
      { params: this.apiService.convertToHttpParams(params) }
    );
  }

  //NOTE: TO BE IGNORED
  getAllContactInfos(): Observable<GetContactInfoDto[]> {
    return this.apiService.get<GetContactInfoDto[]>(this.path);
  }

  getContactInfo(id: number): Observable<GetContactInfoDto> {
    return this.apiService.getById<GetContactInfoDto>(this.path, id);
  }

  createContactInfo(contactInfo: CreateContactInfoDto): Observable<number> {
    return this.apiService.post<any, CreateContactInfoDto>(this.path, contactInfo).pipe(
      map((response) => response.createdContactInfoId)
    );
  }

  updateContactInfo(
    id: number,
    contactInfo: UpdateContactInfoDto
  ): Observable<void> {
    return this.apiService.put<void, UpdateContactInfoDto>(
      `${this.path}/${id}`,
      contactInfo
    );
  }

  deleteContactInfo(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}

//STAGING DATA
// private stagedContactInfo: CreateContactInfoDto & { contactInfoId?: number } | null = null;

// // Getter for staged data
// getStagedContactInfo(): CreateContactInfoDto | null {
//   return this.stagedContactInfo;
// }

// // Setter for staging data
// // Allow optional `contactInfoId` in the staged data
// stageContactInfo(data: CreateContactInfoDto & { contactInfoId?: number }): void {
//   this.stagedContactInfo = data;
// }

// // Clear staged data
// clearStagedContactInfo(): void {
//   this.stagedContactInfo = null;
// }

//NOTE: Poget nuk duhet me ekzistu, qe najsen duhet me shtu ne API
// getContactInfos(): Observable<ContactInfo[]> {
//   return this.apiService.get<ContactInfo[]>(this.path);
// }

// getContactsByContactInfoId(contactInfoId: number) {
//   throw new Error('Method not implemented.');
// }


// createContactInfo(contactInfo: CreateContactInfoDto): Observable<number> {
//   return this.apiService.post<number, CreateContactInfoDto>(
//     this.path,
//     contactInfo
//   );
// }