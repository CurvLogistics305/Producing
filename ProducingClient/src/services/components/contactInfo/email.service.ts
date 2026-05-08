import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateEmailDto } from 'src/DTOs/contacts/email/createEmailDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { UpdateEmailDto } from 'src/DTOs/contacts/email/updateEmailDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root',
})
export class EmailService {
  private path = 'Emails';

  constructor(private apiService: ApiService) { }

  // createEmail(email: CreateEmailDto): Observable<void> {
  //   return this.apiService.post<void, CreateEmailDto>(`${this.path}`, email);
  // }
  createEmail(email: CreateEmailDto): Observable<GetEmailDto> {
    return this.apiService.post<GetEmailDto, CreateEmailDto>(`${this.path}`, email);
  }

  getEmailById(emailId: number): Observable<GetEmailDto> {
    return this.apiService.get<GetEmailDto>(`${this.path}/${emailId}`);
  }

  updateEmail(emailId: number, email: UpdateEmailDto): Observable<void> {
    return this.apiService.put<void, UpdateEmailDto>(
      `${this.path}/${emailId}`,
      email
    );
  }

  deleteEmail(emailId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${emailId}`);
  }

  getEmailsByContactInfoId(contactInfoId: number): Observable<GetEmailDto[]> {
    return this.apiService.get<GetEmailDto[]>(
      `${this.path}/by-contact-info/${contactInfoId}`
    );
  }
}


  // //STAGING DATA
  // private stagedEmails: CreateEmailDto[] = [];

  // getStagedEmails(): CreateEmailDto[] {
  //   return this.stagedEmails;
  // }

  // stageEmails(data: CreateEmailDto[]): void {
  //   this.stagedEmails = [...data];
  // }

  // clearStagedEmails(): void {
  //   this.stagedEmails = [];
  // }