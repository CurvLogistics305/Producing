import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateAssetDto } from 'src/DTOs/asset/createAssetDto';
import { GetAssetDto } from 'src/DTOs/asset/getAssetDto';
import { UpdateAssetDto } from 'src/DTOs/asset/updateAssetDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AssetService {
  private readonly path = 'Assets';

  constructor(private apiService: ApiService) { }

  getAllAssets(): Observable<GetAssetDto[]> {
    return this.apiService.get<GetAssetDto[]>(this.path);
  }

  getAssetById(assetId: number): Observable<GetAssetDto> {
    return this.apiService.get<GetAssetDto>(`${this.path}/${assetId}`);
  }

  createAsset(asset: CreateAssetDto): Observable<number> {
    return this.apiService.post<number, CreateAssetDto>(this.path, asset);
  }

  updateAsset(assetId: number, asset: UpdateAssetDto): Observable<void> {
    return this.apiService.put<void, UpdateAssetDto>(`${this.path}/${assetId}`, asset);
  }

  deleteAsset(assetId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${assetId}`);
  }
}
