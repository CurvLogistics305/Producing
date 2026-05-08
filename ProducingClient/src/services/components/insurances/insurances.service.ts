import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateInsuranceDto } from 'src/DTOs/insurances/createInsuranceDto';
import { GetInsuranceDto } from 'src/DTOs/insurances/getInsuranceDto';
import { UpdateInsuranceDto } from 'src/DTOs/insurances/updateInsuranceDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class InsurancesService {
  private readonly path = 'Insurances';

  constructor(private apiService: ApiService) { }

  getInsuranceById(insuranceId: string): Observable<GetInsuranceDto> {
    return this.apiService.getById<GetInsuranceDto>(`${this.path}`, insuranceId);
  }

  getAllInsurances(): Observable<GetInsuranceDto[]> {
    return this.apiService.get<GetInsuranceDto[]>(this.path);
  }

  createInsurance(insurance: CreateInsuranceDto): Observable<void> {
    return this.apiService.post<void, CreateInsuranceDto>(this.path, insurance);
  }

  updateInsurance(insuranceId: string, insurance: UpdateInsuranceDto): Observable<void> {
    return this.apiService.put<void, UpdateInsuranceDto>(`${this.path}/${insuranceId}`, insurance);
  }

  deleteInsurance(insuranceId: string): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${insuranceId}`);
  }
}
