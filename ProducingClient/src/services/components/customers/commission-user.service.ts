import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCommissionUserDto } from 'src/DTOs/customers/commissionUser/createCommissionUserDto';
import { GetCommissionUserDto } from 'src/DTOs/customers/commissionUser/getCommissionUserDto';
import { UpdateCommissionUserDto } from 'src/DTOs/customers/commissionUser/updateCommissionUserDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CommissionUserService {
  private readonly apiUrl = 'CommissionUsers';

  constructor(private apiService: ApiService) { }

  getCommissionUserById(commissionUserId: number): Observable<GetCommissionUserDto> {
    return this.apiService.get<GetCommissionUserDto>(`${this.apiUrl}/${commissionUserId}`);
  }

  getAllCommissionUsers(): Observable<GetCommissionUserDto[]> {
    return this.apiService.get<GetCommissionUserDto[]>(this.apiUrl);
  }

  createCommissionUser(commissionUserDto: CreateCommissionUserDto): Observable<void> {
    return this.apiService.post<void, CreateCommissionUserDto>(this.apiUrl, commissionUserDto);
  }

  updateCommissionUser(commissionUserId: number, commissionUserDto: UpdateCommissionUserDto): Observable<void> {
    return this.apiService.put<void, UpdateCommissionUserDto>(`${this.apiUrl}/${commissionUserId}`, commissionUserDto);
  }

  deleteCommissionUser(commissionUserId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${commissionUserId}`);
  }
}
