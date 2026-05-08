import { CommonModule, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateTransportationDto } from 'src/DTOs/shipments/transportation/createTransportationDto';
import { GetTransportationDto } from 'src/DTOs/shipments/transportation/getTransportationDto';
import { TransportationCreatorComponent } from '../transportation-creator/transportation-creator.component';

@Component({
  selector: 'app-transportation-handler',
  imports: [
    CommonModule,
    FormsModule,
    NgIf,
    TransportationCreatorComponent
  ],
  templateUrl: './transportation-handler.component.html',
  styleUrl: './transportation-handler.component.css',
  standalone: true
})
export class TransportationHandlerComponent implements OnChanges {

  @Input() transportation: CreateTransportationDto | GetTransportationDto | null = null;
  mappedTransportation: CreateTransportationDto | null = null;

  @Input() carrierId: number | null = null;
  @Input() carrierName: string | null | undefined = null;
  @Input() carrierEmail: string | null | undefined = null;

  @Output() transportationChange = new EventEmitter<CreateTransportationDto | null>();

  isEditing = false;

  get displayTransportation(): CreateTransportationDto | GetTransportationDto | null {
    return this.mappedTransportation || this.transportation;
  }

  // ngOnChanges(changes: SimpleChanges): void {

  //   if (changes['transportation']) {

  //     const value = changes['transportation'].currentValue;

  //     // If transportation exists we show summary mode
  //     if (value) {
  //       this.isEditing = false;
  //     }

  //   }
  // }
  ngOnChanges(changes: SimpleChanges): void {
    if (changes['transportation']) {
      const value = changes['transportation'].currentValue;

      if (value) {
        this.mappedTransportation = this.mapToCreateDto(value);
        this.isEditing = false;
      } else {
        this.mappedTransportation = null;
      }
    }
  }

  startCreate() {
    this.isEditing = true;
  }

  startEdit() {
    this.isEditing = true;
  }

  onCancel() {
    this.isEditing = false;
  }

  // onSave(dto: CreateTransportationDto) {
  //   this.transportation = dto;
  //   this.transportationChange.emit(dto);
  //   this.isEditing = false;
  // }
  onSave(dto: CreateTransportationDto) {
    this.transportationChange.emit(dto);
    this.mappedTransportation = dto;
    this.isEditing = false;
  }

  private mapToCreateDto(
    t: CreateTransportationDto | GetTransportationDto
  ): CreateTransportationDto {
    return {
      transportCode: t.transportCode ?? undefined,

      carrierId: t.carrierId ?? null,
      carrierEmail: t.carrierEmail ?? '',

      freightUOM: t.freightUOM ?? '',
      freightCost: t.freightCost ?? 0,
      freightPrice: t.freightPrice ?? 0, // required fallback
      freightBilling: t.freightBilling ?? '',

      vehicleNumber: t.vehicleNumber ?? '',
      trailerNumber: t.trailerNumber ?? '',
      invoiceNumber: t.invoiceNumber ?? '',

      accountingHold: t.accountingHold ?? false,
      hideCarrier: t.hideCarrier ?? false,

      carrierName: t.carrierName ?? '',
      freightMethod: t.freightMethod ?? '',
      recorderNumber: t.recorderNumber ?? '',
      temperature: this.preserveTemperature(t.temperature)
    };
  }

  private preserveTemperature(value: unknown): string | null {
    if (value == null) return null;

    return typeof value === 'string' ? value : String(value);
  }
}
