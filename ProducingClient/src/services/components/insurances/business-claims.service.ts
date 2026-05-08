import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateBusinessClaimDto } from 'src/DTOs/insurances/businessClaim/createBusinessClaimDto';
import { GetBusinessClaimDto } from 'src/DTOs/insurances/businessClaim/getBusinessClaimDto';
import { UpdateBusinessClaimDto } from 'src/DTOs/insurances/businessClaim/updateBusinessClaimDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class BusinessClaimsService {
  private readonly path = 'BusinessClaims';

  constructor(private apiService: ApiService) { }

  getBusinessClaimById(claimId: number): Observable<GetBusinessClaimDto> {
    return this.apiService.getById<GetBusinessClaimDto>(`${this.path}`, claimId);
  }

  getAllBusinessClaims(): Observable<GetBusinessClaimDto[]> {
    return this.apiService.get<GetBusinessClaimDto[]>(this.path);
  }

  // createBusinessClaim(businessClaim: CreateBusinessClaimDto): Observable<number> {
  //   return this.apiService.post<number, CreateBusinessClaimDto>(this.path, businessClaim);
  // }
  createBusinessClaim(businessClaim: CreateBusinessClaimDto): Observable<GetBusinessClaimDto> {
    return this.apiService.post<GetBusinessClaimDto, CreateBusinessClaimDto>(this.path, businessClaim);
  }

  updateBusinessClaim(claimId: number, businessClaim: UpdateBusinessClaimDto): Observable<void> {
    return this.apiService.put<void, UpdateBusinessClaimDto>(`${this.path}/${claimId}`, businessClaim);
  }

  deleteBusinessClaim(claimId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${claimId}`);
  }
}