import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { GetCountryDto } from 'src/DTOs/contacts/country/getCountryDto';
import { CountryService } from 'src/services/components/contactInfo/country.service';

@Component({
  selector: 'app-country-dropdown',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './country-dropdown.component.html',
  styleUrl: './country-dropdown.component.css'
})
export class CountryDropdownComponent {
  @Input() selectedCountryId: number | null = null;
  @Input() placeholder: string = 'Select Country';

  @Output() countryChanged = new EventEmitter<number | null>();

  countries: GetCountryDto[] = [];

  constructor(private countryService: CountryService) { }

  ngOnInit(): void {
    this.countryService.getAllCountries().subscribe({
      next: (countries) => this.countries = countries,
      error: () => console.error('Failed to load countries')
    });
  }

  onChange(value: any) {
    if (value === null || value === "null") {
      this.countryChanged.emit(null);
    } else {
      this.countryChanged.emit(Number(value));
    }
  }

  getDisplay(country: GetCountryDto): string {
    return `${country.countryName} (${country.phoneCode})`;
  }
}