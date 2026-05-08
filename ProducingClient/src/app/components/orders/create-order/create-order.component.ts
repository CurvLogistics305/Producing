import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { OrderService } from 'src/services/components/orders/order.service';
import { OrderTypesService } from 'src/services/components/orders/order-types.service';
import { OrderStatusService } from 'src/services/components/orders/order-status.service';
import { GetOrderTypeDto } from 'src/DTOs/orders/orderType/getOrderTypeDto';
import { GetOrderStatusDto } from 'src/DTOs/orders/orderStatus/getOrderStatusDto';
import { CustomerDropdownComponent } from '../shared/customer-dropdown/customer-dropdown.component';
import { CarrierDropdownComponent } from '../shared/carrier-dropdown/carrier-dropdown.component';
import { CommonModule, NgFor, NgIf } from '@angular/common';
import { CreateCustomerComponent } from '../../customers/create-customer/create-customer.component';
import { MatDialog } from '@angular/material/dialog';
import { CreateOrderDto } from 'src/DTOs/orders/createOrderDto';
import { OrderProductService } from 'src/services/components/orders/order-product.service';
// import { ProductSelectorComponent } from '../shared/product-selector/product-selector.component';
import { GetProductDto } from 'src/DTOs/products/getProductDto';
import { CostSelectorComponent } from '../shared/cost-selector/cost-selector.component';
import { VendorSelectorComponent } from '../shared/vendor-selector/vendor-selector.component';
import { VendorCreatorComponent } from '../shared/vendor-creator/vendor-creator.component';
import { DirectionService } from 'src/services/components/orders/direction.service';
import { GetDirectionDto } from 'src/DTOs/orders/directions/getDirectionDto';
import { DirectionCreatorComponent } from '../shared/direction-creator/direction-creator.component';
import { ToastrService } from 'ngx-toastr';
import { LocationInfoSelectorComponent } from '../shared/location-info-selector/location-info-selector.component';
import { PickUpSelectorComponent } from '../shared/pick-up-selector/pick-up-selector.component';
import { DeliverySelectorComponent } from '../shared/delivery-selector/delivery-selector.component';
import { LaneSelectorComponent } from '../shared/lane-selector/lane-selector.component';
import { CreateCarrierComponent } from '../../carriers/create-carrier/create-carrier.component';
import { ParentOrderDropdownComponent } from '../shared/parent-order-dropdown/parent-order-dropdown.component';
// import { SelectedProductsComponent } from '../shared/selected-products/selected-products.component';
import { MAT_EXPANSION_PANEL_DEFAULT_OPTIONS, MatExpansionModule, MatExpansionPanelDefaultOptions } from '@angular/material/expansion';
import { MatTooltip } from '@angular/material/tooltip';
import { OrderTypeSelectorComponent } from '../shared/order-type-selector/order-type-selector.component';
import { OrderStatusSelectorComponent } from '../shared/order-status-selector/order-status-selector.component';
import { OrderProductSelection } from 'src/DTOs/orders/orderProduct/ad-hoc/orderProductSelection';
import { Router } from '@angular/router';
import { OrderCostService } from 'src/services/components/orders/order-cost.service';
import { CreateCompleteOrderDto } from 'src/DTOs/orders/createCompleteOrderDto';
import { SelectedProductsService } from 'src/services/shared/selected-products.service';
import { GetVendorDto } from 'src/DTOs/vendor/getVendorDto';
import { UserService } from 'src/services/shared/user.service';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { GetCarrierDto } from 'src/DTOs/carriers/getCarrierDto';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { OrderNavigatorComponent } from '../order-navigator/order-navigator.component';
import { TransportationHandlerComponent } from '../shared/transportation-handler/transportation-handler.component';
import { CarrierService } from 'src/services/components/carriers/carriers.service';
import { CreateTransportationDto } from 'src/DTOs/shipments/transportation/createTransportationDto';
import { BalanceValidationResult } from 'src/DTOs/customers/customerCredit/creditBalance/balanceValidationResult';
import { BuyerBalanceSummaryComponent } from '../shared/buyer-balance-summary/buyer-balance-summary.component';
import { CustomerRoleEnum } from '../../shared/enums/customerRoleEnum';
import { CommoditiesHandlerComponent } from '../shared/commodities-handler/commodities-handler.component';
import { OrderNavigatorLegacyComponent } from '../order-navigator-legacy/order-navigator-legacy.component';
import { OrderSharingComponent } from '../shared/order-sharing/order-sharing.component';
import { OrderSharesService } from 'src/services/components/orders/order-shares.service';
import { CreateOrderSharesDto } from 'src/DTOs/orders/orderShare/createOrderSharesDto';
import { LegacyPoAvailabilityDto } from 'src/DTOs/orders/legacyPoAvailabilityDto';
import { switchMap, of, tap, map, catchError, Subject, debounceTime, distinctUntilChanged, takeUntil, finalize, firstValueFrom } from 'rxjs';
import { OrderNotesComponent } from '../shared/order-notes/order-notes.component';
import { CreateNoteDto } from 'src/DTOs/notes/createNoteDto';
import { OnBehalfOfSelectorComponent } from '../shared/on-behalf-of-selector/on-behalf-of-selector.component';

@Component({
  selector: 'app-create-order',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    //NgIf,
    //NgFor,
    ReactiveFormsModule,
    CustomerDropdownComponent,
    CarrierDropdownComponent,
    TransportationHandlerComponent,
    // ParentOrderDropdownComponent,
    OrderStatusSelectorComponent,
    //OrderTypeSelectorComponent,
    // ProductSelectorComponent,
    // SelectedProductsComponent,
    CommoditiesHandlerComponent,
    // CostSelectorComponent,
    //VendorSelectorComponent,
    //VendorCreatorComponent,
    //DirectionCreatorComponent,
    LocationInfoSelectorComponent,
    PickUpSelectorComponent,
    DeliverySelectorComponent,
    //LaneSelectorComponent,
    // OrderNavigatorComponent,
    OrderNavigatorLegacyComponent,
    BuyerBalanceSummaryComponent,
    OrderSharingComponent,
    OrderNotesComponent,
    OnBehalfOfSelectorComponent,
    MatExpansionModule,
    // MatTooltip
  ],
  templateUrl: './create-order.component.html',
  styleUrl: './create-order.component.css',
  providers: [
    {
      provide: MAT_EXPANSION_PANEL_DEFAULT_OPTIONS,
      useValue: <MatExpansionPanelDefaultOptions>{
        expandedHeight: '48px',
        collapsedHeight: '48px',
        hideToggle: false,
        multi: true,
      },
    },
  ]
})
export class CreateOrderComponent implements OnInit, OnDestroy {
  private readonly NA_UNIT = 'N/A';
  private readonly destroy$ = new Subject<void>();
  private readonly legacyPoInput$ = new Subject<number | null>();

  currentPO: number | null = null;

  showOrderTypeCreate = false;

  orderStatuses: GetOrderStatusDto[] = [];
  directions: GetDirectionDto[] = [];
  isCreatingDirection = false;
  isCreatingVendor = false;

  @ViewChild('orderTypeSelectorRef') orderTypeSelectorComponent!: OrderTypeSelectorComponent;

  @ViewChild(VendorSelectorComponent) vendorSelectorRef!: VendorSelectorComponent;

  orderNotes: CreateNoteDto[] = [];

  isSubmitting = false;
  isCheckingLegacyPo = false;
  validationErrors: string[] = [];
  submitErrorSummary: string | null = null;
  legacyPoAvailability: LegacyPoAvailabilityDto | null = null;
  lastCheckedLegacyPo: number | null = null;

  private lastSubmitSignature: string | null = null;
  private lastSubmitAt = 0;

  orderData: CreateOrderDto = {
    legacyPo: null,

    shipDate: '',

    plannedShipDate: '',
    // actualShipDate: '',

    plannedDeliveryDate: '',
    // actualDeliveryDate: '',

    customerPoNumber: null,
    shipperPoNumber: null,
    // isParentOrder: false,
    // parentOrderId: null,
    // orderTypeId: null,
    orderStatusId: null,
    paymentTerms: 'NET21',
    phase: '',
    lineItemNumberCounter: 0,
    createdById: '',

    buyerCustomerId: 0,
    // shipperVendorCustomerId: 0,
    growerCustomerId: 0,

    customerGlobalRouteId: undefined,
    carrierId: null,
    carrierGlobalRouteId: undefined,
    invoiceDate: undefined,
    paymentDate: undefined,
    copyToCarrierOrder: false,
    //vendorId: 0,
    // directionId: 0,

    // originId: 0,
    // destinationId: 0,

    // startDate: undefined,
    // endDate: undefined,
    shipmentCount: 0,

    // pickUpId: 0,
    // deliveryId: 0,

    totalMiles: 0,
    // laneId: 0,
    productIds: [],
    costIds: [],
    routeIds: [],
    documentIds: [],
  };

  // UI-only mirrors (not part of DTO)
  actualShipDateUI: string = '';
  actualDeliveryDateUI: string = '';

  customerRoles: Array<'buyer' | 'shipperVendor' | 'grower'> = ['buyer', 'shipperVendor', 'grower'];

  customerRoleTypes = CustomerRoleEnum;

  selectedCarrier: GetCarrierDto | null = null;
  selectedCarrierMainEmail: string | null = null;

  transportationData: CreateTransportationDto | null = null;

  canAffordOrder: boolean = true;
  affordabilityMessage: string | null = null;

  showLocations = false;
  showPickUpDelivery = false;

  selectedSharedUserIds: string[] = [];

  onBehalfOfUser: GetUserDto | null = null;

  get isAdminOrAccountant(): boolean {
    return this.userService.hasRole('Admin') || this.userService.hasRole('Accountant');
  }

  constructor(
    private orderService: OrderService,
    private orderSharesService: OrderSharesService,
    private orderTypesService: OrderTypesService,
    private orderStatusService: OrderStatusService,
    private orderProductService: OrderProductService,
    private selectedProductsService: SelectedProductsService,
    private orderCostService: OrderCostService,
    //private directionService: DirectionService,
    private userService: UserService,
    private carrierService: CarrierService,
    private toastr: ToastrService,
    private dialog: MatDialog,
    private router: Router
  ) { }

  ngOnInit(): void {
    //Clear selection state
    this.selectedProductsService.reset();

    // this.loadParentOrders();
    // this.loadOrderTypes();
    this.loadOrderStatuses();
    //this.loadDirections();
    this.loadNextPO();
    this.setupLegacyPoAvailabilityCheck();

    if (!this.orderData.shipDate) {
      this.orderData.shipDate = this.toDateTimeLocal(new Date());
    }

    if (!this.orderData.plannedShipDate) {
      this.orderData.plannedShipDate = this.toDateTimeLocal(new Date());
    }

    if (!this.orderData.plannedDeliveryDate) {
      this.orderData.plannedDeliveryDate = this.toDateTimeLocal(new Date());
    }

    this.actualShipDateUI = this.orderData.plannedShipDate;
    this.actualDeliveryDateUI = this.orderData.plannedDeliveryDate;
  }

  ngOnDestroy(): void {
    this.selectedProductsService.reset();
    this.destroy$.next();
    this.destroy$.complete();
  }

  onSharedUsersChanged(userIds: string[]) {
    this.selectedSharedUserIds = userIds;
  }

  onBehalfOfUserSelected(user: GetUserDto | null) {
    this.onBehalfOfUser = user;
  }

  onPlannedShipDateChange(value: string) {
    this.orderData.plannedShipDate = value;
    this.actualShipDateUI = value;
  }

  onPlannedDeliveryDateChange(value: string) {
    this.orderData.plannedDeliveryDate = value;
    this.actualDeliveryDateUI = value;
  }

  private toDateTimeLocal(date: Date): string {
    const pad = (n: number) => n.toString().padStart(2, '0');

    return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
  }

  loadOrderStatuses() {
    this.orderStatusService.getAllOrderStatuses().subscribe((statuses) => {
      this.orderStatuses = statuses;
    });
  }

  loadNextPO() {
    this.orderService.getCurrentPO().subscribe({
      next: (po) => this.currentPO = po,
      error: () => this.currentPO = null
    });
  }

  onLegacyPoChanged(value: number | string | null): void {
    const normalizedLegacyPo = this.normalizeLegacyPo(value);
    this.orderData.legacyPo = normalizedLegacyPo;

    if (!normalizedLegacyPo) {
      this.legacyPoInput$.next(null);
      return;
    }

    this.legacyPoInput$.next(normalizedLegacyPo);
  }

  addCost(costId: number) {
    if (!this.orderData.costIds) {
      this.orderData.costIds = [];
    }
    if (!this.orderData.costIds.includes(costId)) {
      this.orderData.costIds.push(costId);
    }
  }

  //Balance summaries
  onAffordabilityChanged(result: BalanceValidationResult) {
    this.canAffordOrder = result.canAfford;
    this.affordabilityMessage = result.message ?? null;

    if (
      result.canAfford &&
      result.requiredAmount > 0 &&
      result.remainingBalance === 0
    ) {
      this.toastr.warning(
        'This order will use all remaining customer credit.',
        'Credit Warning'
      );
    }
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

  handleOriginSelected(locationInfoId: number) {
    this.orderData.originId = locationInfoId;
  }

  handleDestinationSelected(locationInfoId: number) {
    this.orderData.destinationId = locationInfoId;
  }

  openCreateCustomerDialog() {
    const dialogRef = this.dialog.open(CreateCustomerComponent, {
      width: '800px',
      height: '600px',
      panelClass: 'new-customer-dialog-container'
    });

    const instance = dialogRef.componentInstance;
    instance.returnToList = false;

    instance.customerCreated.subscribe((newCustomer: GetCustomerDto) => {
      if (newCustomer) {
        //Sync with customer service store
        this.orderData.buyerCustomerId = newCustomer.customerId;

        //Optionally show success feedback
        this.toastr.success(`Added ${newCustomer.name}`);

        //3. Close the dialog
        dialogRef.close();
      }
    });
  }

  openCreateCustomerDialogFor(role: 'buyer' | 'grower'): void {//| 'shipperVendor'
    const dialogRef = this.dialog.open(CreateCustomerComponent, {
      width: '800px',
      height: '600px',
      panelClass: 'new-customer-dialog-container'
    });

    const instance = dialogRef.componentInstance;
    instance.returnToList = false;

    instance.customerCreated.subscribe((newCustomer: GetCustomerDto) => {
      if (newCustomer) {
        switch (role) {
          case 'buyer':
            this.orderData.buyerCustomerId = newCustomer.customerId;
            break;
          // case 'shipperVendor':
          //   this.orderData.shipperVendorCustomerId = newCustomer.customerId;
          //   break;
          case 'grower':
            this.orderData.growerCustomerId = newCustomer.customerId;
            break;
        }

        this.toastr.success(`Added ${newCustomer.name} as ${role}`);
        dialogRef.close();
      }
    });
  }

  getCustomerId(role: 'buyer' | 'grower'): number | null {//| 'shipperVendor'
    switch (role) {
      case 'buyer':
        return this.orderData.buyerCustomerId;
      // case 'shipperVendor':
      //   return this.orderData.shipperVendorCustomerId;
      case 'grower':
        return this.orderData.growerCustomerId;
      default:
        return null;
    }
  }

  setCustomerId(role: 'buyer' | 'grower', value: number | null): void {//| 'shipperVendor' 
    switch (role) {
      case 'buyer':
        this.orderData.buyerCustomerId = value ?? 0;

        this.canAffordOrder = true;
        this.affordabilityMessage = null;
        break;
      // case 'shipperVendor':
      //   this.orderData.shipperVendorCustomerId = value ?? 0;
      //   break;
      case 'grower':
        this.orderData.growerCustomerId = value ?? null;
        break;
    }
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
      this.selectedCarrierMainEmail = c.emails?.length ? c.emails[0].emailAddress : null;
    });
  }

  openCreateCarrierDialog() {
    const dialogRef = this.dialog.open(CreateCarrierComponent, {
      width: '800px',
      height: '600px',
      panelClass: 'new-carrier-dialog-container'
    });

    const instance = dialogRef.componentInstance;
    instance.returnToList = false;

    instance.carrierCreated.subscribe((newCarrier: GetCarrierDto) => {
      if (newCarrier) {
        //Sync with carrier service store
        this.orderData.carrierId = newCarrier.carrierId;

        //Optionally show success feedback
        this.toastr.success(`Added ${newCarrier.name}`);

        dialogRef.close();
      }
    });
  }

  private buildSubmitSignature(dto: CreateCompleteOrderDto): string {
    // frontend only: stable enough for duplicate prevention
    // remove values that change per submit
    const copy: any = structuredClone(dto);

    // appliedOn changes every time -> ignore for signature
    if (copy.orderCosts?.length) {
      copy.orderCosts = copy.orderCosts.map((c: any) => ({ orderId: c.orderId, costId: c.costId }));
    }

    // orderId is always 0 in payload -> ok
    return JSON.stringify(copy);
  }

  get selections(): OrderProductSelection[] {
    return this.selectedProductsService.orderProductSelections;
  }

  get isLegacyPoTaken(): boolean {
    return !!this.orderData.legacyPo
      && this.lastCheckedLegacyPo === this.orderData.legacyPo
      && this.legacyPoAvailability?.isAvailable === false;
  }

  private normalizeLegacyPo(value: number | string | null): number | null {
    if (value === null || value === undefined || value === '') {
      return null;
    }

    const parsed = Number(value);

    if (!Number.isInteger(parsed) || parsed <= 0) {
      return null;
    }

    return parsed;
  }

  private resetLegacyPoAvailability(): void {
    this.isCheckingLegacyPo = false;
    this.legacyPoAvailability = null;
    this.lastCheckedLegacyPo = null;
  }

  private setupLegacyPoAvailabilityCheck(): void {
    this.legacyPoInput$.pipe(
      debounceTime(400),
      distinctUntilChanged(),
      tap((legacyPo) => {
        if (!legacyPo) {
          this.resetLegacyPoAvailability();
          return;
        }

        this.isCheckingLegacyPo = true;
        this.legacyPoAvailability = null;
      }),
      switchMap((legacyPo) => {
        if (!legacyPo) {
          return of(null);
        }

        return this.orderService.checkLegacyPoAvailability(legacyPo).pipe(
          catchError(() => of(null)),
          finalize(() => this.isCheckingLegacyPo = false)
        );
      }),
      takeUntil(this.destroy$)
    ).subscribe((result) => {
      if (!result) {
        this.legacyPoAvailability = null;
        return;
      }

      this.lastCheckedLegacyPo = result.legacyPo;
      this.legacyPoAvailability = result;
    });
  }

  private async verifyLegacyPoBeforeSubmit(): Promise<boolean> {
    const legacyPo = this.orderData.legacyPo;

    if (!legacyPo) {
      return true;
    }

    this.isCheckingLegacyPo = true;

    try {
      const availability = await firstValueFrom(
        this.orderService.checkLegacyPoAvailability(legacyPo)
      );

      this.lastCheckedLegacyPo = availability.legacyPo;
      this.legacyPoAvailability = availability;

      if (!availability.isAvailable) {
        const identifier = availability.existingCustomId
          ? ` (${availability.existingCustomId})`
          : '';

        this.validationErrors = [
          `Legacy PO ${legacyPo} is already in use${identifier}.`
        ];
        this.submitErrorSummary = 'Please fix the errors below.';
        this.toastr.error(this.validationErrors[0], 'Validation Error');
        return false;
      }

      return true;
    } catch {
      this.validationErrors = ['Unable to verify Legacy PO availability right now.'];
      this.submitErrorSummary = 'Please try again.';
      this.toastr.error(this.validationErrors[0], 'Validation Error');
      return false;
    } finally {
      this.isCheckingLegacyPo = false;
    }
  }

  private validateOrder(): string[] {
    const errors: string[] = [];

    if (!this.orderData.legacyPo) {
      errors.push("You're missing the PO number (LEGACY)")
    }

    if (this.isCheckingLegacyPo) {
      errors.push('Legacy PO availability is still being checked.');
    }

    if (this.isLegacyPoTaken) {
      errors.push(`Legacy PO ${this.orderData.legacyPo} is already assigned to another order.`);
    }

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

    // if (!this.orderData.shipperVendorCustomerId) {
    //   errors.push("You're missing the Shipper/Vendor (Customer).");
    // }

    // if (!this.orderData.carrierId || this.orderData.carrierId <= 0) {
    //   errors.push("You're missing the Carrier.");
    // }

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

    return errors;
  }

  handleSubmit(event: Event): void {
    event.preventDefault();
    event.stopPropagation();

    this.onSubmit();
  }

  async onSubmit(): Promise<void> {
    // Hard lock: prevent double click / enter spam
    if (this.isSubmitting) return;

    const currentUserId = this.userService.currentUserValue?.userId;

    if (!currentUserId) {
      this.validationErrors = ['Unable to save right now. User session is still loading. Please try again and make sure you are logged in.'];
      this.submitErrorSummary = 'Please try again, refresh the page or ensure you are logged in.';
      this.toastr.error(this.validationErrors[0], 'Validation Error');
      return;
    }

    this.validationErrors = this.validateOrder();
    this.submitErrorSummary = null;

    if (this.validationErrors.length) {
      this.submitErrorSummary = 'Please fix the errors below.';
      this.toastr.error(this.validationErrors.join('\n'), 'Validation Error');
      return;
    }

    const legacyPoAvailable = await this.verifyLegacyPoBeforeSubmit();
    if (!legacyPoAvailable) {
      return;
    }

    const effectiveCreatorId = this.onBehalfOfUser?.userId ?? currentUserId;

    if (this.onBehalfOfUser) {
      const actingUser = this.userService.currentUserValue;
      this.orderNotes = [
        ...this.orderNotes,
        {
          content: `This order was created by ${actingUser?.firstName ?? ''} ${actingUser?.lastName ?? ''} on behalf of ${this.onBehalfOfUser.firstName} ${this.onBehalfOfUser.lastName}.`.trim(),
          createdById: currentUserId,
          orderId: 0
        }
      ];
    }

    const completeDto: CreateCompleteOrderDto = {
      ...this.orderData,
      createdById: effectiveCreatorId,

      shipDate: new Date(this.orderData.shipDate).toISOString(),
      plannedShipDate: new Date(this.orderData.plannedShipDate).toISOString(),
      plannedDeliveryDate: new Date(this.orderData.plannedDeliveryDate).toISOString(),

      transportation: this.transportationData,

      orderProducts: this.selections.map(rawSelection => {
        const p = this.normalizeSelection(rawSelection);

        return {
          orderId: 0,
          productId: p.productId,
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
          shipperVendorCustomerId: p.shipperVendorCustomerId,
          pickupNumber: p.pickupNumber,
          label: p.label
        };
      }),

      orderCosts: (this.orderData.costIds ?? []).map(c => ({
        orderId: 0,
        costId: c,
        appliedOn: new Date()
      })),

      orderRoutes: [],
      orderDocuments: [],
      documentIds: [],
      equipmentIds: [],
      orderShipments: [],
      flexAttributes: [],
      payments: [],
      invoices: [],
      deductions: [],
      ltlShipmentServiceWrappers: [],
      notes: this.orderNotes
    };

    // Prevent rapid re-submit of same order payload (10 seconds)
    const signature = this.buildSubmitSignature(completeDto);
    const now = Date.now();

    if (this.lastSubmitSignature === signature && (now - this.lastSubmitAt) < 10_000) {
      this.submitErrorSummary = 'This order is already being submitted. Please wait.';
      this.toastr.warning(this.submitErrorSummary);
      return;
    }

    this.isSubmitting = true;
    this.lastSubmitSignature = signature;
    this.lastSubmitAt = now;

    this.orderService.createCompleteOrder(completeDto).pipe(
      switchMap((createdOrder) => {
        const orderId = createdOrder.orderId;

        console.log('SHARE PAYLOAD', {
          orderId,
          userIds: this.selectedSharedUserIds
        });

        // No shares → just continue
        if (!this.selectedSharedUserIds?.length) {
          return of(createdOrder);
        }

        const shareDto: CreateOrderSharesDto = {
          orderId,
          userIds: [...this.selectedSharedUserIds]
        };

        // Chain share creation
        return this.orderSharesService.createOrReplaceShares(shareDto).pipe(
          tap(() => console.log('Order shares created')),
          map(() => createdOrder),
          catchError((err) => {
            console.error('Order shares failed:', err);
            console.log('STATUS:', err.status);
            console.log('ERROR FULL:', err);
            console.log('ERROR BODY:', err.error);

            // Do NOT break flow — order already created
            this.toastr.warning('Order created, but sharing failed');

            return of(createdOrder);
          })
        );
      })
    ).subscribe({
      next: (createdOrder) => {
        this.toastr.success(`Order #${createdOrder.customId} created successfully!`);
        this.router.navigate(['/orders']);
      },
      error: (err) => {
        console.error('Order creation error:', err);

        let backendMessage: string | null = null;

        if (err?.error?.errors && typeof err.error.errors === 'object') {
          try {
            backendMessage = Object.values(err.error.errors).flat().join(' ');
          } catch {
            backendMessage = null;
          }
        }

        if (!backendMessage && typeof err?.error?.message === 'string') {
          backendMessage = err.error.message;
        }

        if (!backendMessage && typeof err?.error?.title === 'string') {
          backendMessage = err.error.title;
        }

        if (backendMessage) {
          this.validationErrors = [backendMessage];
          this.toastr.error('Please fix the errors below.');
        } else {
          this.toastr.error('Failed to create order.');
        }

        this.isSubmitting = false;
      },
      complete: () => {
        this.isSubmitting = false;
      }
    });
  }
}
