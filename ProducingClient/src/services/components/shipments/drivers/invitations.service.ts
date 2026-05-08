import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateInvitationDto } from 'src/DTOs/shipments/drivers/invitations/createInvitationDto';
import { GetInvitationDto } from 'src/DTOs/shipments/drivers/invitations/getInvitationDto';
import { UpdateInvitationDto } from 'src/DTOs/shipments/drivers/invitations/updateInvitationDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class InvitationsService {
  private readonly path = 'Invitations';

  constructor(private apiService: ApiService) { }

  getInvitationById(invitationId: number): Observable<GetInvitationDto> {
    return this.apiService.getById<GetInvitationDto>(`${this.path}`, invitationId);
  }

  getAllInvitations(): Observable<GetInvitationDto[]> {
    return this.apiService.get<GetInvitationDto[]>(this.path);
  }

  createInvitation(invitation: CreateInvitationDto): Observable<void> {
    return this.apiService.post<void, CreateInvitationDto>(this.path, invitation);
  }

  updateInvitation(invitationId: number, invitation: UpdateInvitationDto): Observable<void> {
    return this.apiService.put<void, UpdateInvitationDto>(`${this.path}/${invitationId}`, invitation);
  }

  deleteInvitation(invitationId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${invitationId}`);
  }
}

