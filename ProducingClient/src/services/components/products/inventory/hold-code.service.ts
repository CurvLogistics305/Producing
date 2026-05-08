import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateHoldCodeDto } from 'src/DTOs/products/inventory/holdCode/createHoldCodeDto';
import { GetHoldCodeDto } from 'src/DTOs/products/inventory/holdCode/getHoldCodeDto';
import { UpdateHoldCodeDto } from 'src/DTOs/products/inventory/holdCode/updateHoldCodeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class HoldCodeService {
  private readonly path = 'HoldCodes';

  constructor(private apiService: ApiService) { }

  getHoldCodeById(holdCodeId: number): Observable<GetHoldCodeDto> {
    return this.apiService.getById<GetHoldCodeDto>(this.path, holdCodeId);
  }

  getAllHoldCodes(): Observable<GetHoldCodeDto[]> {
    return this.apiService.get<GetHoldCodeDto[]>(this.path);
  }

  createHoldCode(holdCode: CreateHoldCodeDto): Observable<void> {
    return this.apiService.post<void, CreateHoldCodeDto>(this.path, holdCode);
  }

  updateHoldCode(holdCodeId: number, holdCode: UpdateHoldCodeDto): Observable<void> {
    return this.apiService.put<void, UpdateHoldCodeDto>(`${this.path}/${holdCodeId}`, holdCode);
  }

  deleteHoldCode(holdCodeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${holdCodeId}`);
  }
}
