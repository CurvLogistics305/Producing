import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateSteamShipLineDto } from 'src/DTOs/shipments/steamShipLine/createSteamShipLineDto';
import { GetSteamShipLineDto } from 'src/DTOs/shipments/steamShipLine/getSteamShipLineDto';
import { UpdateSteamShipLineDto } from 'src/DTOs/shipments/steamShipLine/updateSteamShipLineDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class SteamShipLineService {
  private readonly path = 'SteamShipLines';

  constructor(private apiService: ApiService) { }

  getSteamShipLineById(steamShipLineId: number): Observable<GetSteamShipLineDto> {
    return this.apiService.getById<GetSteamShipLineDto>(`${this.path}`, steamShipLineId);
  }

  getAllSteamShipLines(): Observable<GetSteamShipLineDto[]> {
    return this.apiService.get<GetSteamShipLineDto[]>(this.path);
  }

  createSteamShipLine(steamShipLine: CreateSteamShipLineDto): Observable<void> {
    return this.apiService.post<void, CreateSteamShipLineDto>(this.path, steamShipLine);
  }

  updateSteamShipLine(steamShipLineId: number, steamShipLine: UpdateSteamShipLineDto): Observable<void> {
    return this.apiService.put<void, UpdateSteamShipLineDto>(`${this.path}/${steamShipLineId}`, steamShipLine);
  }

  deleteSteamShipLine(steamShipLineId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${steamShipLineId}`);
  }
}
