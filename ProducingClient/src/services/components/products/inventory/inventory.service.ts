import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateInventoryDto } from 'src/DTOs/products/inventory/createInventoryDto';
import { GetInventoryDto } from 'src/DTOs/products/inventory/getInventoryDto';
import { UpdateInventoryDto } from 'src/DTOs/products/inventory/updateInventoryDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class InventoryService {
  private readonly path = 'Inventories';

  constructor(private apiService: ApiService) { }

  getInventoryById(inventoryId: number): Observable<GetInventoryDto> {
    return this.apiService.getById<GetInventoryDto>(this.path, inventoryId);
  }

  getAllInventories(): Observable<GetInventoryDto[]> {
    return this.apiService.get<GetInventoryDto[]>(this.path);
  }

  createInventory(inventory: CreateInventoryDto): Observable<void> {
    return this.apiService.post<void, CreateInventoryDto>(this.path, inventory);
  }

  updateInventory(inventoryId: number, inventory: UpdateInventoryDto): Observable<void> {
    return this.apiService.put<void, UpdateInventoryDto>(`${this.path}/${inventoryId}`, inventory);
  }

  deleteInventory(inventoryId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${inventoryId}`);
  }
}