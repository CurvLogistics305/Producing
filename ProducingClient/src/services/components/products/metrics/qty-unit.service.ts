import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateQtyUnitDto } from 'src/DTOs/products/metrics/qtyUnit/createQtyUnitDto';
import { GetQtyUnitDto } from 'src/DTOs/products/metrics/qtyUnit/getQtyUnitDto';
import { UpdateQtyUnitDto } from 'src/DTOs/products/metrics/qtyUnit/updateQtyUnitDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class QtyUnitService {
  private readonly path = 'QtyUnits';

  constructor(private apiService: ApiService) { }

  getQtyUnitById(qtyUnitId: number): Observable<GetQtyUnitDto> {
    return this.apiService.getById<GetQtyUnitDto>(this.path, qtyUnitId);
  }

  getAllQtyUnits(): Observable<GetQtyUnitDto[]> {
    return this.apiService.get<GetQtyUnitDto[]>(this.path);
  }

  createQtyUnit(qtyUnit: CreateQtyUnitDto): Observable<GetQtyUnitDto> {
    return this.apiService.post<GetQtyUnitDto, CreateQtyUnitDto>(this.path, qtyUnit);
  }

  updateQtyUnit(qtyUnitId: number, qtyUnit: UpdateQtyUnitDto): Observable<void> {
    return this.apiService.put<void, UpdateQtyUnitDto>(`${this.path}/${qtyUnitId}`, qtyUnit);
  }

  deleteQtyUnit(qtyUnitId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${qtyUnitId}`);
  }
}