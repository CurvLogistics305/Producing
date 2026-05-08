import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { GetCarrierDto } from 'src/DTOs/carriers/getCarrierDto';
import { GetCountryDto } from 'src/DTOs/contacts/country/getCountryDto';
import { CarrierService } from 'src/services/components/carriers/carriers.service';
import { CountryService } from 'src/services/components/contactInfo/country.service';
import { CarrierDetailsComponent } from '../carrier-details/carrier-details.component';

@Component({
  selector: 'app-carrier-layout',
  standalone: true,
  imports: [
    CommonModule,
    CarrierDetailsComponent
  ],
  templateUrl: './carrier-layout.component.html',
  styleUrl: './carrier-layout.component.css'
})
export class CarrierLayoutComponent implements OnInit, OnDestroy {
  carrierId = 0;
  carrier: GetCarrierDto | null = null;
  loading = true;
  errorMessage: string | null = null;
  countriesById: Record<number, GetCountryDto> = {};

  private readonly destroy$ = new Subject<void>();

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly carrierService: CarrierService,
    private readonly countryService: CountryService
  ) { }

  ngOnInit(): void {
    this.carrierId = Number(this.route.snapshot.paramMap.get('carrierId'));

    if (!this.carrierId) {
      this.errorMessage = 'Invalid carrier id.';
      this.loading = false;
      return;
    }

    this.loadCarrier();
    this.loadCountries();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  goBack(): void {
    void this.router.navigate(['/carriers']);
  }

  goToEdit(): void {
    void this.router.navigate(['/carriers/edit', this.carrierId]);
  }

  getDisplayValue(value: unknown, fallback = 'N/A'): string {
    if (value === null || value === undefined) {
      return fallback;
    }

    if (typeof value === 'string') {
      const trimmed = value.trim();
      return trimmed.length > 0 ? trimmed : fallback;
    }

    return `${value}`;
  }

  getStatusLabel(): string {
    return this.carrier?.carrierStatus?.statusName || 'Unassigned';
  }

  getPrimaryEmail(): string {
    const email = this.carrier?.emails?.find(item => item.isPrimary) ?? this.carrier?.emails?.[0];
    return this.getDisplayValue(email?.emailAddress);
  }

  getPrimaryPhone(): string {
    const phone = this.carrier?.phones?.find(item => item.isPrimary) ?? this.carrier?.phones?.[0];
    return this.getDisplayValue(phone?.number);
  }

  getPrimaryCountry(): string {
    const address = this.carrier?.addresses?.find(item => item.isPrimary) ?? this.carrier?.addresses?.[0];
    if (!address?.countryId) {
      return 'N/A';
    }

    return this.countriesById[address.countryId]?.countryName ?? 'N/A';
  }

  private loadCarrier(): void {
    this.loading = true;

    this.carrierService.getCarrierById(this.carrierId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: carrier => {
          this.carrier = carrier;
          this.loading = false;
        },
        error: () => {
          this.errorMessage = 'Failed to load carrier details.';
          this.loading = false;
        }
      });
  }

  private loadCountries(): void {
    this.countryService.getAllCountries()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: countries => {
          this.countriesById = countries.reduce<Record<number, GetCountryDto>>((acc, country) => {
            acc[country.countryId] = country;
            return acc;
          }, {});
        },
        error: () => { }
      });
  }
}
