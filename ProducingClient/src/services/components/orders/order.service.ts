import { HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from 'src/services/global/api.service';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { UpdateOrderDto } from 'src/DTOs/orders/updateOrderDto';
import { GetParentOrderDto } from 'src/DTOs/orders/getParentOrderDto';
import { CreateOrderDto } from 'src/DTOs/orders/createOrderDto';
import { CreateCompleteOrderDto } from 'src/DTOs/orders/createCompleteOrderDto';
import { OrderQueryParameters } from 'src/DTOs/orders/queryParameters/orderQueryParameters';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { OrderNavigationResponseDto } from 'src/DTOs/orders/orderSummary/orderNavigationResponseDto';
import { BillOfLadingTemplateDataDto } from 'src/models/documents/billOfLading/billOfLadingTemplateDataDto';
import { PassingTemplateDataDto } from 'src/models/documents/passing/passingTemplateDataDto';
import { InvoiceTemplateDataDto } from 'src/models/documents/invoice/invoiceTemplateDataDto';
import { BuyerConfirmationTemplateDataDto } from 'src/models/documents/buyerConfirmation/buyerConfirmationTemplateDataDto';
import { CanadianConfirmationTemplateDataDto } from 'src/models/documents/canadianConfirmation/canadianConfirmationTemplateDataDto';
import { DeliveryConfirmationTemplateDataDto } from 'src/models/documents/deliveryConfirmation/deliveryConfirmationTemplateDataDto';
import { FileJacketTemplateDataDto } from 'src/models/documents/fileJacket/fileJacketTemplateDataDto';
import { ShipperConfirmationTemplateDataDto } from 'src/models/documents/shipperConfirmation/shipperConfirmationTemplateDataDto';
import { TruckManifestTemplateDataDto } from 'src/models/documents/truckManifest/truckManifestTemplateDataDto';
import { UpdateOrderStatusRequestDto } from 'src/DTOs/orders/orderStatusHistory/updateOrderStatusRequestDto';
import { UpdateCompleteOrderDto } from 'src/DTOs/orders/updateCompleteOrderDto';
import { LegacyPoAvailabilityDto } from 'src/DTOs/orders/legacyPoAvailabilityDto';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private readonly path = 'Orders';

  constructor(private apiService: ApiService) { }

  //NOTE: Ignore for now
  getAllOrders(): Observable<GetOrderDto[]> {
    return this.apiService.get<GetOrderDto[]>(this.path);
  }

  //NOTE: Implement subject based stream sikur te Carriers
  getPagedOrders(params: OrderQueryParameters): Observable<PaginatedResult<GetOrderDto>> {
    return this.apiService.get<PaginatedResult<GetOrderDto>>(
      `${this.path}/paged`,
      { params: this.apiService.convertToHttpParams(params) }
    );
  }

  getOrderById(orderId: number): Observable<GetOrderDto> {
    return this.apiService.getById<GetOrderDto>(this.path, orderId);
  }

  // createOrder(order: CreateOrderDto): Observable<number> {
  //   return this.apiService.post<number, CreateOrderDto>(this.path, order);
  // }

  // updateOrder(orderId: number, order: UpdateOrderDto): Observable<void> {
  //   return this.apiService.put<void, UpdateOrderDto>(`${this.path}/${orderId}`, order);
  // }

  //PROPER UPDATE ENDPOINT
  editComplete(orderId: number, order: UpdateCompleteOrderDto): Observable<void> {
    return this.apiService.put<void, UpdateCompleteOrderDto>(`${this.path}/edit-complete/${orderId}`, order)
  }

  deleteOrder(orderId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${orderId}`);
  }

  getOrdersByCustomerId(customerId: number): Observable<GetOrderDto[]> {
    return this.apiService.get<GetOrderDto[]>(`${this.path}/by-customerId/${customerId}`);
  }

  // updateOrderStatus(orderId: number, newStatusId: number): Observable<void> {
  //   return this.apiService.put<void, number>(`${this.path}/${orderId}/status`, newStatusId);
  // }
  updateOrderStatus(orderId: number, dto: UpdateOrderStatusRequestDto): Observable<void> {
    return this.apiService.put<void, UpdateOrderStatusRequestDto>(
      `${this.path}/${orderId}/status`,
      dto
    );
  }

  createCompleteOrder(
    completeOrderDto: CreateCompleteOrderDto
  ): Observable<GetOrderDto> {
    return this.apiService.post<GetOrderDto, CreateCompleteOrderDto>(
      `${this.path}/CreateCompleteOrder`,
      completeOrderDto
    );
  }

  getPostedOrders(params: OrderQueryParameters): Observable<PaginatedResult<GetOrderDto>> {

    params.orderStatusId = 6;

    return this.apiService.get<PaginatedResult<GetOrderDto>>(
      `orders/posted`,
      { params: this.apiService.convertToHttpParams(params) }
    );
  }

  //Acounting Oriented

  //Navigator
  getOrderSummaryByPO(po: number): Observable<OrderNavigationResponseDto> {
    return this.apiService.get<OrderNavigationResponseDto>(`${this.path}/navigator/by-po/${po}`);
  }

  goToNextPO(po: number): Observable<OrderNavigationResponseDto> {
    return this.apiService.get<OrderNavigationResponseDto>(
      `${this.path}/navigator/next-from/${po}`
    );
  }

  goToPreviousPO(po: number): Observable<OrderNavigationResponseDto> {
    return this.apiService.get<OrderNavigationResponseDto>(
      `${this.path}/navigator/previous-from/${po}`
    );
  }

  searchPO(po: number): Observable<OrderNavigationResponseDto> {
    return this.getOrderSummaryByPO(po);
  }

  getCurrentPO(): Observable<number> {
    return this.apiService.get<number>(`${this.path}/po/peek`);
  }

  checkLegacyPoAvailability(legacyPo: number): Observable<LegacyPoAvailabilityDto> {
    return this.apiService.get<LegacyPoAvailabilityDto>(
      `${this.path}/legacy-po/${legacyPo}/availability`
    );
  }

  // LEGACY Navigator
  getOrderSummaryByLegacyPO(legacyPo: number, scopedUserId?: string): Observable<OrderNavigationResponseDto> {
    const params = scopedUserId ? new HttpParams().set('scopedUserId', scopedUserId) : undefined;
    return this.apiService.get<OrderNavigationResponseDto>(
      `${this.path}/legacy-navigator/by-legacyPo/${legacyPo}`,
      params ? { params } : undefined
    );
  }

  goToNextLegacyPO(legacyPo: number, scopedUserId?: string): Observable<OrderNavigationResponseDto> {
    const params = scopedUserId ? new HttpParams().set('scopedUserId', scopedUserId) : undefined;
    return this.apiService.get<OrderNavigationResponseDto>(
      `${this.path}/legacy-navigator/next-from/${legacyPo}`,
      params ? { params } : undefined
    );
  }

  goToPreviousLegacyPO(legacyPo: number, scopedUserId?: string): Observable<OrderNavigationResponseDto> {
    const params = scopedUserId ? new HttpParams().set('scopedUserId', scopedUserId) : undefined;
    return this.apiService.get<OrderNavigationResponseDto>(
      `${this.path}/legacy-navigator/previous-from/${legacyPo}`,
      params ? { params } : undefined
    );
  }

  searchLegacyPO(legacyPo: number, scopedUserId?: string): Observable<OrderNavigationResponseDto> {
    return this.getOrderSummaryByLegacyPO(legacyPo, scopedUserId);
  }

  getMaxLegacyPO(scopedUserId?: string): Observable<number> {
    const params = scopedUserId ? new HttpParams().set('scopedUserId', scopedUserId) : undefined;
    return this.apiService.get<number>(
      `${this.path}/legacy-navigator/max`,
      params ? { params } : undefined
    );
  }

  getMinLegacyPO(scopedUserId?: string): Observable<number> {
    const params = scopedUserId ? new HttpParams().set('scopedUserId', scopedUserId) : undefined;
    return this.apiService.get<number>(
      `${this.path}/legacy-navigator/min`,
      params ? { params } : undefined
    );
  }

  //Documentation
  getBolData(orderId: number) {
    return this.apiService.get<BillOfLadingTemplateDataDto>(`${this.path}/${orderId}/bol-data`);
  }

  getInvoiceData(orderId: number) {
    return this.apiService.get<InvoiceTemplateDataDto>(`${this.path}/${orderId}/invoice-data`);
  }

  getPassingData(orderId: number) {
    return this.apiService.get<PassingTemplateDataDto>(`${this.path}/${orderId}/passing-data`);
  }

  // getShipperConfirmationData(orderId: number) {
  //   return this.apiService.get<ShipperConfirmationTemplateDataDto>(`${this.path}/${orderId}/shipper-confirmation-data`);
  // }
  getShipperConfirmationData(orderId: number) {
    return this.apiService.get<ShipperConfirmationTemplateDataDto[]>(`${this.path}/${orderId}/shipper-confirmation-data`);
  }

  getTruckManifestData(orderId: number) {
    return this.apiService.get<TruckManifestTemplateDataDto>(`${this.path}/${orderId}/truck-manifest-data`);
  }

  getBuyerConfirmationData(orderId: number) {
    return this.apiService.get<BuyerConfirmationTemplateDataDto>(`${this.path}/${orderId}/buyer-confirmation-data`);
  }

  getDeliveryConfirmationData(orderId: number) {
    return this.apiService.get<DeliveryConfirmationTemplateDataDto>(`${this.path}/${orderId}/delivery-confirmation-data`);
  }

  getCanadianConfirmationData(orderId: number) {
    return this.apiService.get<CanadianConfirmationTemplateDataDto>(`${this.path}/${orderId}/canadian-confirmation-data`);
  }

  getFileJacketData(orderId: number) {
    return this.apiService.get<FileJacketTemplateDataDto>(`${this.path}/${orderId}/file-jacket-data`);
  }
}

// getOrdersPaginated(query: OrderQueryParameters): Observable<PaginatedResult<GetOrderDto>> {
//   const params = new HttpParams({ fromObject: query as any });
//   return this.apiService.get<PaginatedResult<GetOrderDto>>(`${this.path}/paginated`, { params });
// }

// getParentOrders(): Observable<GetParentOrderDto[]> {
//   return this.apiService.get<GetParentOrderDto[]>(`${this.path}/parent-orders`);
// }
