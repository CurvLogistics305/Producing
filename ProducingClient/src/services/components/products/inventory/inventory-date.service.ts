import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateInventoryDateDto } from 'src/DTOs/products/inventory/inventoryDate/createInventoryDateDto';
import { GetInventoryDateDto } from 'src/DTOs/products/inventory/inventoryDate/getInventoryDateDto';
import { UpdateInventoryDateDto } from 'src/DTOs/products/inventory/inventoryDate/updateInventoryDateDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class InventoryDateService {
  private readonly path = 'InventoryDates';

  constructor(private apiService: ApiService) { }

  getInventoryDateById(inventoryDateId: number): Observable<GetInventoryDateDto> {
    return this.apiService.getById<GetInventoryDateDto>(this.path, inventoryDateId);
  }

  getAllInventoryDates(): Observable<GetInventoryDateDto[]> {
    return this.apiService.get<GetInventoryDateDto[]>(this.path);
  }

  createInventoryDate(inventoryDate: CreateInventoryDateDto): Observable<void> {
    return this.apiService.post<void, CreateInventoryDateDto>(this.path, inventoryDate);
  }

  updateInventoryDate(inventoryDateId: number, inventoryDate: UpdateInventoryDateDto): Observable<void> {
    return this.apiService.put<void, UpdateInventoryDateDto>(`${this.path}/${inventoryDateId}`, inventoryDate);
  }

  deleteInventoryDate(inventoryDateId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${inventoryDateId}`);
  }
}

