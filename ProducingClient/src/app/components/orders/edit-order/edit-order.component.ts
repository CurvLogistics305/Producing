import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { Observable, of } from 'rxjs';
import { catchError, switchMap } from 'rxjs/operators';
import { CreateOrderAuditLogDto } from 'src/DTOs/orders/orderAuditLog/createOrderAuditLogDto';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { OrderSharesService } from 'src/services/components/orders/order-shares.service';
import { CreateOrderSharesDto } from 'src/DTOs/orders/orderShare/createOrderSharesDto';
import { OrderSharingComponent } from '../shared/order-sharing/order-sharing.component';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { OrderProductSelection } from 'src/DTOs/orders/orderProduct/ad-hoc/orderProductSelection';
import { GetOrderProductDto } from 'src/DTOs/orders/orderProduct/getOrderProductDto';
import { OrderService } from 'src/services/components/orders/order.service';
import { SelectedProductsService } from 'src/services/shared/selected-products.service';
import { CommoditiesHandlerComponent } from '../shared/commodities-handler/commodities-handler.component';
import { UpdateOrderDto } from 'src/DTOs/orders/updateOrderDto';
import { TransportationHandlerComponent } from '../shared/transportation-handler/transportation-handler.component';
import { CustomerDropdownComponent } from '../shared/customer-dropdown/customer-dropdown.component';
import { BuyerBalanceSummaryComponent } from '../shared/buyer-balance-summary/buyer-balance-summary.component';
import { OrderStatusChangeComponent } from '../order-view/order-status-history/order-status-change/order-status-change.component';
import { PickUpSelectorComponent } from '../shared/pick-up-selector/pick-up-selector.component';
import { DeliverySelectorComponent } from '../shared/delivery-selector/delivery-selector.component';
import { CarrierDropdownComponent } from '../shared/carrier-dropdown/carrier-dropdown.component';
import { LocationInfoSelectorComponent } from '../shared/location-info-selector/location-info-selector.component';
import { GetCarrierDto } from 'src/DTOs/carriers/getCarrierDto';
import { GetTransportationDto } from 'src/DTOs/shipments/transportation/getTransportationDto';
import { MatDialog } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { CreateTransportationDto } from 'src/DTOs/shipments/transportation/createTransportationDto';
import { CarrierService } from 'src/services/components/carriers/carriers.service';
import { CustomerRoleEnum } from '../../shared/enums/customerRoleEnum';
import { UserService } from 'src/services/shared/user.service';
import { CreateOrderProductDto } from 'src/DTOs/orders/orderProduct/createOrderProductDto';
import { UpdateCompleteOrderDto } from 'src/DTOs/orders/updateCompleteOrderDto';
import { OrderNotesComponent } from '../shared/order-notes/order-notes.component';

interface SnapshotProduct {
  orderProductId: number;
  entityLabel: string;
  orderedQuantity: number;
  quantityUnit: string;
  price: number;
  cost: number;
  uom: string | null;
  pickupNumber: string | null;
  label: string | null;
  shipperVendorCustomerId: number | null;
  temperature: string | null;
}

interface OrderEditSnapshot {
  shipDate: string;
  plannedShipDate: string;
  actualShipDate: string;
  plannedDeliveryDate: string;
  actualDeliveryDate: string;
  customerPONumber: string | null;
  shipperPONumber: string | null;
  paymentTerms: string;
  phase: string;
  totalMiles: number;
  buyerCustomerId: number | null;
  buyerCustomerName: string;
  growerCustomerId: number | null;
  growerCustomerName: string;
  carrierId: number | null;
  freightCost: number | null;
  freightPrice: number | null;
  freightBilling: string | null;
  freightUOM: string | null;
  transportTemperature: string | null;
  products: SnapshotProduct[];
}

@Component({
  selector: 'app-edit-order',
  imports: [
    CommonModule,
    FormsModule,
    OrderStatusChangeComponent,
    CustomerDropdownComponent,
    BuyerBalanceSummaryComponent,
    CommoditiesHandlerComponent,
    TransportationHandlerComponent,
    PickUpSelectorComponent,
    DeliverySelectorComponent,
    CarrierDropdownComponent,
    LocationInfoSelectorComponent,
    OrderSharingComponent,
    OrderNotesComponent
  ],
  templateUrl: './edit-order.component.html',
  styleUrl: './edit-order.component.css',
  standalone: true
})
export class EditOrderComponent implements OnInit {
  private readonly NA_UNIT = 'N/A';

  private loadedPayloadSignature: string | null = null;
  private loadedSharesSignature: string | null = null;
  private beforeSnapshot: OrderEditSnapshot | null = null;

  order!: GetOrderDto;
  orderId!: number;

  orderData!: UpdateOrderDto;

  // UI mirrors (same as CreateOrder)
  actualShipDateUI: string = '';
  actualDeliveryDateUI: string = '';

  customerRoleTypes = CustomerRoleEnum;

  transportationData: CreateTransportationDto | null = null;

  selectedCarrier: GetCarrierDto | null = null;
  selectedCarrierMainEmail: string | null = null;

  showLocations = false;
  showPickUpDelivery = false;

  canAffordOrder = true;
  affordabilityMessage: string | null = null;

  validationErrors: string[] = [];
  submitErrorSummary: string | null = null;

  isSubmitting = false;

  isFormLocked = false;

  existingShareUserIds: string[] = [];
  selectedSharedUserIds: string[] = [];

  constructor(
    private orderService: OrderService,
    private orderSharesService: OrderSharesService,
    private selectedProductsService: SelectedProductsService,
    private route: ActivatedRoute,
    private carrierService: CarrierService,
    private userService: UserService,
    private orderAuditLogService: OrderAuditLogService,
    private dialog: MatDialog,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {

    this.orderId = Number(this.route.snapshot.paramMap.get('id'));

    if (!this.orderId) {
      console.error('No order id provided');
      return;
    }

    this.loadOrder(this.orderId);

    // Subscribe to product changes
    this.selectedProductsService.orderProductSelections$.subscribe(() => {
      this.validateOnProductChange();
    });
  }

  get isVoided(): boolean {
    return this.order?.orderStatus?.name === 'Voided';
  }

  private evaluateEditLock(): void {
    if (!this.order) return;

    const user = this.userService.currentUserValue;

    if (!user) return;

    const isAccountant = this.userService.hasRole('Accountant');
    const statusName = this.order?.orderStatus?.name;

    this.isFormLocked =
      (statusName === 'Posted' && !isAccountant) ||
      statusName === 'Voided';
  }

  get canEditOrder(): boolean {

    if (!this.order) return false;

    const isAccountant = this.userService.hasRole('Accountant');
    const statusName = this.order.orderStatus?.name;

    if (statusName === 'Voided') return false;
    if (statusName === 'Posted' && !isAccountant) return false;

    return true;
  }

  reloadOrder() {
    this.loadOrder(this.orderId);
  }

  onSharedUsersChanged(userIds: string[]) {
    this.selectedSharedUserIds = userIds;
  }

  private normalizeShareUserIds(userIds: string[] | null | undefined): string[] {
    return [...new Set((userIds ?? []).filter(id => !!id))].sort();
  }

  private buildPayloadSignature(payload: UpdateCompleteOrderDto): string {
    return JSON.stringify(payload);
  }

  private buildSharesSignature(userIds: string[] | null | undefined): string {
    return JSON.stringify(this.normalizeShareUserIds(userIds));
  }

  private refreshLoadedSignatures(): void {
    if (!this.orderData) return;

    this.loadedPayloadSignature = this.buildPayloadSignature(this.buildUpdatePayload());
    this.loadedSharesSignature = this.buildSharesSignature(this.existingShareUserIds);
  }

  private updateOrderShares(): Observable<void> {
    const existingUserIds = this.normalizeShareUserIds(this.existingShareUserIds);
    const selectedUserIds = this.normalizeShareUserIds(this.selectedSharedUserIds);

    const sharesUnchanged =
      existingUserIds.length === selectedUserIds.length &&
      existingUserIds.every((id, index) => id === selectedUserIds[index]);

    if (sharesUnchanged) {
      return of(void 0);
    }

    if (!selectedUserIds.length) {
      return this.orderSharesService.deleteByOrderId(this.orderId);
    }

    const shareDto: CreateOrderSharesDto = {
      orderId: this.orderId,
      userIds: selectedUserIds
    };

    return this.orderSharesService.createOrReplaceShares(shareDto);
  }

  loadOrder(orderId: number) {

    this.orderSharesService.getByOrderId(orderId).subscribe(shares => {
      this.existingShareUserIds = shares.map(s => s.userId);
      this.selectedSharedUserIds = [...this.existingShareUserIds];
      this.refreshLoadedSignatures();
    });

    this.orderService.getOrderById(orderId).subscribe(order => {

      this.order = order;

      console.log('ORDER FROM API', order);
      console.log('ORDER DATA BEFORE BUILD', this.orderData);

      this.evaluateEditLock();

      this.selectedCarrier = order.carrier ?? null;

      this.selectedCarrierMainEmail =
        order.carrier?.emails?.length
          ? order.carrier.emails[0].emailAddress
          : null;

      this.selectedProductsService.initializeSelections(
        order.orderProducts?.length
          ? this.mapProductsToSelections(order.orderProducts)
          : []
      );

      // convert dates to datetime-local strings
      const shipDate = this.toDateTimeLocal(order.shipDate);
      const plannedShip = this.toDateTimeLocal(order.plannedShipDate);
      const plannedDelivery = this.toDateTimeLocal(order.plannedDeliveryDate);

      this.actualShipDateUI = this.toDateTimeLocal(order.actualShipDate);
      this.actualDeliveryDateUI = this.toDateTimeLocal(order.actualDeliveryDate);

      // this.transportationData = order.transportation ?? null;
      this.transportationData = this.mapToCreateTransportationDto(order.transportation);

      this.orderData = {
        updatedById: '',

        customId: order.customId,

        shipDate: shipDate,
        plannedShipDate: plannedShip,
        actualShipDate: this.toDateTimeLocal(order.actualShipDate),

        plannedDeliveryDate: plannedDelivery,
        actualDeliveryDate: this.toDateTimeLocal(order.actualDeliveryDate),

        customerPONumber: order.customerPONumber ?? null,
        shipperPONumber: order.shipperPONumber ?? null,

        orderStatusId: order.orderStatusId,

        paymentTerms: order.paymentTerms || 'NET21',
        phase: order.phase,

        buyerCustomerId: order.buyerCustomerId ?? null,
        growerCustomerId: order.growerCustomerId ?? null,

        carrierId: order.carrierId ?? null,

        // transportationId: order.transportationId,
        // transportation: order.transportation,

        originId: order.originId ?? undefined,
        destinationId: order.destinationId ?? undefined,

        pickUpId: order.pickUpId ?? undefined,
        deliveryId: order.deliveryId ?? undefined,

        totalMiles: order.totalMiles
      };

      this.refreshLoadedSignatures();
      this.beforeSnapshot = this.captureSnapshot(order);

    });

  }

  private mapProductsToSelections(products: GetOrderProductDto[]): OrderProductSelection[] {
    return products.map(p => ({

      orderProductId: p.id,

      rowId: `existing-${p.id}`,

      productId: p.productId,
      productName: p.product?.name ?? '',

      orderedQuantity: p.orderedQuantity,
      quantityUnit: p.quantityUnit,

      uom: p.uom,
      pallets: p.pallets,

      requiresOrganicCertification: p.requiresOrganicCertification,
      organicCertificationVerified: p.organicCertificationVerified,
      conventional: p.conventional,

      temperature: p.temperature,
      temperatureType: p.temperatureType,

      price: p.price,
      cost: p.cost,

      shipperVendorCustomerId: p.shipperVendorCustomerId ?? null,
      pickupNumber: p.pickupNumber,
      label: p.label

    }));
  }

  private mapSelectionsToCreateDtos(): CreateOrderProductDto[] {
    return this.selectedProductsService.orderProductSelections.map(rawSelection => {
      const p = this.normalizeSelection(rawSelection);

      return ({
        orderId: this.orderId,

        productId: p.productId,

        uom: p.uom,
        pallets: p.pallets,

        requiresOrganicCertification: p.requiresOrganicCertification,
        organicCertificationVerified: p.organicCertificationVerified,
        conventional: p.conventional,

        orderedQuantity: p.orderedQuantity,
        quantityUnit: p.quantityUnit,

        temperature: p.temperature,
        temperatureType: p.temperatureType,

        price: p.price,
        cost: p.cost,

        shipperVendorCustomerId: p.shipperVendorCustomerId,

        pickupNumber: p.pickupNumber,
        label: p.label
      });
    });
  }

  private buildUpdatePayload(): UpdateCompleteOrderDto {
    const currentUserId = this.userService.currentUserValue?.userId;

    this.orderData.actualShipDate = this.actualShipDateUI || undefined;
    this.orderData.actualDeliveryDate = this.actualDeliveryDateUI || undefined;

    return {
      updatedById: currentUserId ?? this.orderData.updatedById,

      shipDate: this.orderData.shipDate,

      plannedShipDate: this.orderData.plannedShipDate,
      actualShipDate: this.orderData.actualShipDate,

      plannedDeliveryDate: this.orderData.plannedDeliveryDate,
      actualDeliveryDate: this.orderData.actualDeliveryDate,

      customerPONumber: this.orderData.customerPONumber,
      shipperPONumber: this.orderData.shipperPONumber,

      paymentTerms: this.orderData.paymentTerms,
      phase: this.orderData.phase,

      buyerCustomerId: this.orderData.buyerCustomerId!,
      growerCustomerId: this.orderData.growerCustomerId,

      carrierId: this.orderData.carrierId,

      transportation: this.transportationData ?? null,

      originId: this.orderData.originId,
      destinationId: this.orderData.destinationId,

      pickUpId: this.orderData.pickUpId,
      deliveryId: this.orderData.deliveryId,

      totalMiles: this.orderData.totalMiles,

      orderProducts: this.mapSelectionsToCreateDtos()
    };
  }

  get orderTotalCost(): number {
    return this.selectedProductsService.orderProductSelections
      .reduce((sum, p) => {
        const qty = this.getEffectiveOrderedQuantity(p);
        const price = p.price ?? 0;
        const lineTotal = qty < 0 ? qty * Math.abs(price) : qty * price;
        return sum + lineTotal;
      }, 0);
  }

  private isAdjustmentLine(selection: OrderProductSelection): boolean {
    return selection.quantityUnit === this.NA_UNIT;
  }

  private getEffectiveOrderedQuantity(selection: OrderProductSelection): number {
    if (this.isAdjustmentLine(selection)) {
      return selection.orderedQuantity ?? 1;
    }
    return selection.orderedQuantity ?? 0;
  }

  private normalizeSelection(selection: OrderProductSelection): OrderProductSelection {
    if (!this.isAdjustmentLine(selection)) {
      return selection;
    }

    return {
      ...selection,
      orderedQuantity: this.getEffectiveOrderedQuantity(selection),
      uom: null,
      pallets: null,
      temperature: null
    };
  }

  onPlannedShipDateChange(value: string) {
    this.orderData.plannedShipDate = value;
    this.actualShipDateUI = value;
  }

  onPlannedDeliveryDateChange(value: string) {
    this.orderData.plannedDeliveryDate = value;
    this.actualDeliveryDateUI = value;
  }

  private toDateTimeLocal(date: Date | string | null | undefined): string {

    if (!date) return '';

    const d = new Date(date);

    // Ignore invalid / MinValue dates
    if (!d || d.getFullYear() <= 1) {
      return '';
    }

    const pad = (n: number) => n.toString().padStart(2, '0');

    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
  }

  onCarrierSelected(carrierId: number | null) {

    this.orderData.carrierId = carrierId;

    if (!carrierId) {
      this.selectedCarrier = null;
      this.selectedCarrierMainEmail = null;
      return;
    }

    this.carrierService.getCarrierById(carrierId).subscribe(c => {

      this.selectedCarrier = c;

      this.selectedCarrierMainEmail =
        c.emails?.length ? c.emails[0].emailAddress : null;

    });

  }

  openCreateCarrierDialog() {
    console.log('open create carrier dialog');
  }

  openCreateCustomerDialogFor(type: 'buyer' | 'grower') {
    console.log('open create customer dialog for', type);
  }

  onAffordabilityChanged(event: any) {
    this.canAffordOrder = event.canAfford;
    this.affordabilityMessage = event.message;
  }

  handleOriginSelected(locationInfoId: number) {
    this.orderData.originId = locationInfoId;
  }

  handleDestinationSelected(locationInfoId: number) {
    this.orderData.destinationId = locationInfoId;
  }

  private validateOrder(): string[] {
    const errors: string[] = [];

    if (!this.orderData.shipDate) {
      errors.push("You're missing the Ship Date.");
    }

    if (!this.orderData.plannedShipDate) {
      errors.push("You're missing the Planned Ship Date (Loading Date).");
    }

    if (!this.orderData.plannedDeliveryDate) {
      errors.push("You're missing the Planned Delivery Date.");
    }

    if (!this.canAffordOrder) {
      errors.push(this.affordabilityMessage ?? 'Insufficient customer credit.');
    }

    if (!this.orderData.orderStatusId) {
      errors.push("You're missing the Order Status.");
    }

    if (!this.orderData.buyerCustomerId) {
      errors.push("You're missing the Buyer (Customer).");
    }

    const selections = this.selectedProductsService.orderProductSelections
      .filter(s => s.productId);

    if (!selections.length) {
      errors.push("You're missing Order Products.");
    } else {
      selections.forEach(rawSelection => {
        const s = this.normalizeSelection(rawSelection);

        const issues: string[] = [];

        if (!this.isAdjustmentLine(s) && this.getEffectiveOrderedQuantity(s) === 0) {
          issues.push('quantity');
        }

        if (!s.quantityUnit) {
          issues.push('unit');
        }

        if (!s.shipperVendorCustomerId) {
          issues.push('shipper/vendor');
        }

        if (s.price == null) {
          issues.push('price');
        }

        if (this.isAdjustmentLine(s) && s.cost == null) {
          issues.push('cost');
        }

        if (issues.length) {
          errors.push(
            `Product ${s.productId} is missing: ${issues.join(', ')}.`
          );
        }

      });
    }

    if (this.transportationData) {
      const t = this.transportationData;

      const issues: string[] = [];

      if (!t.freightBilling?.trim()) {
        issues.push('freight billing');
      }

      if (!t.freightUOM?.trim()) {
        issues.push('freight UOM');
      }

      if (t.freightCost == null || t.freightCost < 0) {
        issues.push('freight cost');
      }

      if (t.freightPrice == null || t.freightPrice < 0) {
        issues.push('freight price');
      }

      if (issues.length) {
        errors.push(
          `Transportation is missing: ${issues.join(', ')}.`
        );
      }
    }

    console.log('Final validation errors:', errors);
    return errors;
  }

  private validateOnProductChange() {
    // Only validate if orderData exists (prevents initial undefined error)
    if (this.orderData) {
      this.validationErrors = this.validateOrder();
    }
  }

  handleSubmit() {
    const currentUserId = this.userService.currentUserValue?.userId;

    if (!currentUserId) {
      this.validationErrors = ['Unable to save right now. User session is still loading. Please try again.'];
      this.submitErrorSummary = 'Please try again, refresh the page or ensure you are logged in.';
      this.toastr.error(this.validationErrors[0], 'Save failed', { timeOut: 8000 });
      return;
    }

    this.orderData.updatedById = currentUserId;

    // ALWAYS validate first
    this.validationErrors = this.validateOrder();

    if (this.validationErrors.length) {
      this.submitErrorSummary = 'Please fix the errors below.';
      this.toastr.error(this.validationErrors.join('\n'));
      return;  // <-- THIS STOPS THE SUBMIT
    }

    // Prevent double submit AFTER validation
    if (this.isSubmitting) return;

    const payload = this.buildUpdatePayload();
    const payloadSignature = this.buildPayloadSignature(payload);
    const sharesSignature = this.buildSharesSignature(this.selectedSharedUserIds);

    if (
      payloadSignature === this.loadedPayloadSignature &&
      sharesSignature === this.loadedSharesSignature
    ) {
      this.toastr.info('No changes to save.');
      return;
    }

    this.isSubmitting = true;

    console.log("UpdateCompleteOrder payload", payload);

    this.orderService.editComplete(this.orderId, payload).pipe(
      switchMap(() => {
        const auditLogs = this.buildAuditLogs(payload, currentUserId);
        const auditPost$ = auditLogs.length
          ? this.orderAuditLogService.batchCreate({ logs: auditLogs })
          : of(void 0 as void);
        return auditPost$.pipe(
          catchError(() => of(void 0 as void)),
          switchMap(() =>
            this.updateOrderShares().pipe(
              catchError(err => {
                console.error('Shares update failed:', err);
                this.toastr.warning('Order saved, but sharing could not be updated.');
                return of(void 0 as void);
              })
            )
          )
        );
      })
    ).subscribe({
      next: () => {
        this.loadedPayloadSignature = payloadSignature;
        this.loadedSharesSignature = sharesSignature;
        this.toastr.success("Order updated successfully");
        this.reloadOrder();
      },
      error: (err) => {
        console.error("Order update failed", err);
        const message = err?.error?.Message || err?.error?.message || "Failed to update order.";
        this.toastr.error(message, "Save failed", { timeOut: 8000 });
        this.isSubmitting = false;
      },
      complete: () => {
        this.isSubmitting = false;
      }
    });
  }

  //Transportation helper:
  private mapToCreateTransportationDto(
    t: GetTransportationDto | null
  ): CreateTransportationDto | null {
    if (!t) return null;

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
      temperature: this.preserveTransportationTemperature(t.temperature)
    };
  }

  private preserveTransportationTemperature(value: unknown): string | null {
    if (value == null) return null;

    return typeof value === 'string' ? value : String(value);
  }

  private captureSnapshot(order: GetOrderDto): OrderEditSnapshot {
    const t = this.transportationData;
    return {
      shipDate: this.orderData.shipDate ?? '',
      plannedShipDate: this.orderData.plannedShipDate ?? '',
      actualShipDate: this.orderData.actualShipDate ?? '',
      plannedDeliveryDate: this.orderData.plannedDeliveryDate ?? '',
      actualDeliveryDate: this.orderData.actualDeliveryDate ?? '',
      customerPONumber: this.orderData.customerPONumber ?? null,
      shipperPONumber: this.orderData.shipperPONumber ?? null,
      paymentTerms: this.orderData.paymentTerms ?? '',
      phase: this.orderData.phase ?? '',
      totalMiles: this.orderData.totalMiles ?? 0,
      buyerCustomerId: this.orderData.buyerCustomerId ?? null,
      buyerCustomerName: order.buyerCustomer?.name ?? '',
      growerCustomerId: this.orderData.growerCustomerId ?? null,
      growerCustomerName: order.growerCustomer?.name ?? '',
      carrierId: this.orderData.carrierId ?? null,
      freightCost: t?.freightCost ?? null,
      freightPrice: t?.freightPrice ?? null,
      freightBilling: t?.freightBilling ?? null,
      freightUOM: t?.freightUOM ?? null,
      transportTemperature: t?.temperature ?? null,
      products: (order.orderProducts ?? []).map(p => ({
        orderProductId: p.id,
        entityLabel: `${p.product?.name ?? ''} (${p.product?.customId ?? ''})`,
        orderedQuantity: p.orderedQuantity,
        quantityUnit: p.quantityUnit,
        price: p.price,
        cost: p.cost,
        uom: p.uom ?? null,
        pickupNumber: p.pickupNumber ?? null,
        label: p.label ?? null,
        shipperVendorCustomerId: p.shipperVendorCustomerId ?? null,
        temperature: p.temperature ?? null
      }))
    };
  }

  private buildAuditLogs(payload: UpdateCompleteOrderDto, userId: string): CreateOrderAuditLogDto[] {
    if (!this.beforeSnapshot) return [];

    const before = this.beforeSnapshot;
    const logs: CreateOrderAuditLogDto[] = [];
    const base = { orderId: this.orderId, userId };

    const str = (v: unknown): string => v == null ? '' : String(v);

    const addHeader = (fieldName: string, oldVal: unknown, newVal: unknown) => {
      if (str(oldVal) !== str(newVal)) {
        logs.push({ ...base, eventType: 'HeaderChanged', fieldName, oldValue: str(oldVal) || null, newValue: str(newVal) || null });
      }
    };

    addHeader('Ship Date', before.shipDate, payload.shipDate);
    addHeader('Planned Ship Date', before.plannedShipDate, payload.plannedShipDate);
    addHeader('Actual Ship Date', before.actualShipDate, payload.actualShipDate);
    addHeader('Planned Delivery Date', before.plannedDeliveryDate, payload.plannedDeliveryDate);
    addHeader('Actual Delivery Date', before.actualDeliveryDate, payload.actualDeliveryDate);
    addHeader('Customer PO Number', before.customerPONumber, payload.customerPONumber);
    addHeader('Shipper PO Number', before.shipperPONumber, payload.shipperPONumber);
    addHeader('Payment Terms', before.paymentTerms, payload.paymentTerms);
    addHeader('Phase', before.phase, payload.phase);
    addHeader('Total Miles', before.totalMiles, payload.totalMiles);

    if (before.buyerCustomerId !== payload.buyerCustomerId) {
      logs.push({ ...base, eventType: 'HeaderChanged', fieldName: 'Buyer', oldValue: before.buyerCustomerName || null, newValue: str(payload.buyerCustomerId) || null });
    }
    if (before.growerCustomerId !== payload.growerCustomerId) {
      logs.push({ ...base, eventType: 'HeaderChanged', fieldName: 'Grower', oldValue: before.growerCustomerName || null, newValue: str(payload.growerCustomerId) || null });
    }
    if (before.carrierId !== payload.carrierId) {
      logs.push({ ...base, eventType: 'HeaderChanged', fieldName: 'Carrier', oldValue: str(before.carrierId) || null, newValue: str(payload.carrierId) || null });
    }

    if (payload.transportation) {
      const t = payload.transportation;
      addHeader('Freight Cost', before.freightCost, t.freightCost);
      addHeader('Freight Price', before.freightPrice, t.freightPrice);
      addHeader('Freight Billing', before.freightBilling, t.freightBilling);
      addHeader('Freight UOM', before.freightUOM, t.freightUOM);
      addHeader('Transport Temperature', before.transportTemperature, t.temperature);
    }

    const currentSelections = this.selectedProductsService.orderProductSelections;
    const beforeById = new Map(before.products.map(p => [p.orderProductId, p]));
    const afterIds = new Set(currentSelections.filter(s => s.orderProductId).map(s => s.orderProductId!));

    for (const bp of before.products) {
      if (!afterIds.has(bp.orderProductId)) {
        logs.push({ ...base, eventType: 'LineChanged', entityLabel: bp.entityLabel, fieldName: 'Removed', oldValue: bp.entityLabel, newValue: null });
      }
    }

    for (const sel of currentSelections) {
      if (!sel.orderProductId) {
        const label = sel.productName ?? `Product ${sel.productId}`;
        logs.push({ ...base, eventType: 'LineChanged', entityLabel: label, fieldName: 'Added', oldValue: null, newValue: label });
        continue;
      }

      const bp = beforeById.get(sel.orderProductId);
      if (!bp) continue;

      const label = bp.entityLabel;
      const addLine = (fieldName: string, oldVal: unknown, newVal: unknown) => {
        if (str(oldVal) !== str(newVal)) {
          logs.push({ ...base, eventType: 'LineChanged', entityLabel: label, fieldName, oldValue: str(oldVal) || null, newValue: str(newVal) || null });
        }
      };

      addLine('Quantity', bp.orderedQuantity, sel.orderedQuantity);
      addLine('Quantity Unit', bp.quantityUnit, sel.quantityUnit);
      addLine('Price', bp.price, sel.price);
      addLine('Cost', bp.cost, sel.cost);
      addLine('UOM', bp.uom, sel.uom);
      addLine('Pickup Number', bp.pickupNumber, sel.pickupNumber);
      addLine('Label', bp.label, sel.label);
      addLine('Shipper/Vendor', bp.shipperVendorCustomerId, sel.shipperVendorCustomerId);
      addLine('Temperature', bp.temperature, sel.temperature);
    }

    return logs;
  }
}
