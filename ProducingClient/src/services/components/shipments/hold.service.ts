import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateHoldDto } from 'src/DTOs/shipments/hold/createHoldDto';
import { GetHoldDto } from 'src/DTOs/shipments/hold/getHoldDto';
import { UpdateHoldDto } from 'src/DTOs/shipments/hold/updateHoldDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class HoldService {
  private readonly path = 'Holds';

  constructor(private apiService: ApiService) { }

  getHoldById(holdId: string): Observable<GetHoldDto> {
    return this.apiService.getById<GetHoldDto>(this.path, holdId);
  }

  getAllHolds(): Observable<GetHoldDto[]> {
    return this.apiService.get<GetHoldDto[]>(this.path);
  }

  createHold(hold: CreateHoldDto): Observable<void> {
    return this.apiService.post<void, CreateHoldDto>(this.path, hold);
  }

  updateHold(holdId: string, hold: UpdateHoldDto): Observable<void> {
    return this.apiService.put<void, UpdateHoldDto>(`${this.path}/${holdId}`, hold);
  }

  deleteHold(holdId: string): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${holdId}`);
  }
}
