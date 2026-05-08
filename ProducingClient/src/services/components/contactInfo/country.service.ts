import { Injectable } from '@angular/core';
import { BehaviorSubject, catchError, Observable, of, shareReplay, switchMap, take, tap } from 'rxjs';
import { CreateCountryDto } from 'src/DTOs/contacts/country/createCountryDto';
import { GetCountryDto } from 'src/DTOs/contacts/country/getCountryDto';
import { UpdateCountryDto } from 'src/DTOs/contacts/country/updateCountryDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CountryService {
  private readonly path = 'Countries';

  // Cache
  //private countryCache$ = new BehaviorSubject<GetCountryDto[] | null>(null);
  private countriesCache: GetCountryDto[] = [];

  constructor(private apiService: ApiService) { }

  createCountry(country: CreateCountryDto): Observable<void> {
    return this.apiService.post<void, CreateCountryDto>(`${this.path}`, country);
  }

  getCountryById(countryId: number): Observable<GetCountryDto> {
    return this.apiService.get<GetCountryDto>(`${this.path}/${countryId}`);
  }

  // getAllCountries(): Observable<GetCountryDto[]> {
  //   return this.apiService.get<GetCountryDto[]>(`${this.path}`);
  // }

  // Improved method with caching
  // getAllCountries(): Observable<GetCountryDto[]> {
  //   if (this.countryCache$.value) {
  //     return of(this.countryCache$.value);
  //   }

  //   return this.apiService.get<GetCountryDto[]>(`${this.path}`).pipe(
  //     catchError((error) => {
  //       console.error('Error fetching countries', error);
  //       return of([]); // Return an empty array in case of an error
  //     }),
  //     take(1), // Ensures only one API call
  //     shareReplay(1), // Cache the result for all subscribers
  //     switchMap((countries) => {
  //       this.countryCache$.next(countries);
  //       return of(countries);
  //     })
  //   );
  // }

  // // Method to clear the cache if needed
  // clearCache(): void {
  //   this.countryCache$.next(null);
  // }

  getAllCountries(): Observable<GetCountryDto[]> {
    if (this.countriesCache.length > 0) {
      console.log('Returning cached countries:', this.countriesCache);
      return of(this.countriesCache); // Return cached data if available
    }
    console.log('Fetching countries from API');
    return this.apiService.get<GetCountryDto[]>('Countries').pipe(
      tap((countries) => {
        this.countriesCache = countries;
        console.log('Cached countries:', this.countriesCache);
      })
    );
  }

  updateCountry(countryId: number, country: UpdateCountryDto): Observable<void> {
    return this.apiService.put<void, UpdateCountryDto>(`${this.path}/${countryId}`, country);
  }

  deleteCountry(countryId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${countryId}`);
  }

  getCountriesByIds(countryIds: number[]): Observable<GetCountryDto[]> {
    return this.apiService.post<GetCountryDto[], number[]>(`${this.path}/by-ids`, countryIds);
  }
}
