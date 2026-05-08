import { Injectable } from '@angular/core';
import { BehaviorSubject, map } from 'rxjs';
import { OrderProductSelection } from 'src/DTOs/orders/orderProduct/ad-hoc/orderProductSelection';

@Injectable({
  providedIn: 'root'
})
export class SelectedProductsService {
  private selectionsSubject = new BehaviorSubject<OrderProductSelection[]>([]);
  orderProductSelections$ = this.selectionsSubject.asObservable();

  get orderProductSelections(): OrderProductSelection[] {
    return this.selectionsSubject.value;
  }

  orderTotal$ = this.orderProductSelections$.pipe(
    map(selections =>
      selections.reduce((sum, p) =>
        sum + (p.orderedQuantity ?? 0) * (p.price ?? 0), 0
      )
    )
  );

  addRowSelection(rowId: string, productId: number, productName: string = '') {
    const selection: OrderProductSelection = {
      rowId,
      productId,
      productName,
      orderedQuantity: 1,
      quantityUnit: '',
      uom: null,
      pallets: null,
      requiresOrganicCertification: false,
      organicCertificationVerified: false,
      conventional: false,
      temperature: null,
      temperatureType: 'F',
      price: 0,
      cost: 0,
      shipperVendorCustomerId: null,
      pickupNumber: null,
      label: null
    };

    this.selectionsSubject.next([
      ...this.selectionsSubject.value.filter(s => s.rowId !== rowId),
      selection
    ]);
  }

  updateRowSelection(rowId: string, updated: Partial<OrderProductSelection>) {
    const updatedSelections = this.selectionsSubject.value.map(sel =>
      sel.rowId === rowId ? { ...sel, ...updated } : sel
    );
    this.selectionsSubject.next(updatedSelections);
  }

  removeByRowId(rowId: string) {
    const filtered = this.selectionsSubject.value.filter(s => s.rowId !== rowId);
    this.selectionsSubject.next(filtered);
  }

  reset() {
    this.selectionsSubject.next([]);
  }

  //FOR EDIT ORDER
  initializeSelections(selections: OrderProductSelection[]) {
    this.selectionsSubject.next(selections);
  }
}