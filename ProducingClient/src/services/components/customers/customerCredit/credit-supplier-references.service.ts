import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCreditSupplierReferenceDto } from 'src/DTOs/customers/customerCredit/creditSupplierReference/createCreditSupplierReferenceDto';
import { GetCreditSupplierReferenceDto } from 'src/DTOs/customers/customerCredit/creditSupplierReference/getCreditSupplierReferenceDto';
import { UpdateCreditSupplierReferenceDto } from 'src/DTOs/customers/customerCredit/creditSupplierReference/updateCreditSupplierReferenceDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CreditSupplierReferencesService {
  private readonly apiUrl = 'CreditSupplierReferences';

  constructor(private apiService: ApiService) { }

  getReferenceById(id: number): Observable<GetCreditSupplierReferenceDto> {
    return this.apiService.get<GetCreditSupplierReferenceDto>(
      `${this.apiUrl}/${id}`
    );
  }

  getReferencesByCreditApplication(creditAppId: number): Observable<GetCreditSupplierReferenceDto[]> {
    return this.apiService.get<GetCreditSupplierReferenceDto[]>(
      `${this.apiUrl}/ByCreditApp/${creditAppId}`
    );
  }

  createReference(
    dto: CreateCreditSupplierReferenceDto
  ): Observable<number> {
    return this.apiService.post<number, CreateCreditSupplierReferenceDto>(
      this.apiUrl,
      dto
    );
  }

  updateReference(
    id: number,
    dto: UpdateCreditSupplierReferenceDto
  ): Observable<void> {
    return this.apiService.put<void, UpdateCreditSupplierReferenceDto>(
      `${this.apiUrl}/${id}`,
      dto
    );
  }

  deleteReference(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${id}`);
  }
}