import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { GlobalSearchResultDto } from 'src/models/globalSearch/globalSearchResultDto';
import { ApiService } from '../global/api.service';

@Injectable({
  providedIn: 'root'
})
export class SearchService {
  private readonly path = 'Search';

  constructor(private apiService: ApiService) { }

  search(query: string): Observable<GlobalSearchResultDto> {
    if (!query || !query.trim()) {
      return of({
        customers: [],
        orders: [],
        carriers: [],
        products: [],
        contacts: [],
        documents: []
      });
    }

    const params = this.apiService.convertToHttpParams({ query });

    return this.apiService.get<GlobalSearchResultDto>(this.path, { params });
  }
}