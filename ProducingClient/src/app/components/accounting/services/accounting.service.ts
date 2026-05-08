import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, of, delay, tap } from 'rxjs';
import { GetAccountingNotificationRecipientDto } from 'src/DTOs/accounting/notificationRecipients/getAccountingNotificationRecipientDto';
import { CreateAccountingNotificationRecipientDto } from 'src/DTOs/accounting/notificationRecipients/createAccountingNotificationRecipientDto';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { GenerateShipperConfirmationDto } from 'src/DTOs/accounting/generateShipperConfirmationDto';
import { SendShipperConfirmationEmailDto } from 'src/DTOs/accounting/sendShipperConfirmationEmailDto';
import { GetDocumentInstanceDto } from 'src/DTOs/document/documentInstance/getDocumentInstanceDto';
import { FinancialReportDto } from 'src/DTOs/accounting/financialReports/financialReportDto';
import { FinancialQueryParameters } from 'src/DTOs/accounting/financialReports/financialQueryParameters';
import { SalesPersonSummaryDto } from 'src/DTOs/accounting/salesPeople/salesPersonSummaryDto';
import { SalesPersonOrderRowDto } from 'src/DTOs/accounting/salesPeople/salesPersonOrderRowDto';
import { SalesPersonOrderQueryParameters } from 'src/DTOs/accounting/salesPeople/salesPersonOrderQueryParameters';
import { SalesPersonTeamStatsDto } from 'src/DTOs/accounting/salesPeople/salesPersonTeamStatsDto';
import { AccountingDashboardDto } from 'src/DTOs/accounting/accountingDashboardDto';
import { AgingCustomerGroupDto } from 'src/DTOs/accounting/aging/agingCustomerGroupDto';
import { CommissionGroupDto } from 'src/DTOs/accounting/commissions/commissionGroupDto';
import { VendorPayableGroupDto } from 'src/DTOs/accounting/payables/vendorPayableGroupDto';
import { UpdatePayableRowDto } from 'src/DTOs/accounting/payables/updatePayableRowDto';
import { BatchPayVendorDto } from 'src/DTOs/accounting/payables/batchPayVendorDto';
import { AgingQueryParameters } from 'src/DTOs/accounting/queryParameters/agingQueryParameters';
import { ReceivableCustomerGroupDto } from 'src/DTOs/accounting/receivables/receivableCustomerGroupDto';
import { UpdateReceivableRowDto } from 'src/DTOs/accounting/receivables/updateReceivableRowDto';
import { BatchReceiveCustomerDto } from 'src/DTOs/accounting/receivables/batchReceiveCustomerDto';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { OrderQueryParameters } from 'src/DTOs/orders/queryParameters/orderQueryParameters';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AccountingService {

  private dashboardSubject = new BehaviorSubject<AccountingDashboardDto | null>(null);
  dashboard$ = this.dashboardSubject.asObservable();

  constructor(private apiService: ApiService) { }

  getDashboard(): Observable<AccountingDashboardDto> {
    if (this.dashboardSubject.value) {
      return of(this.dashboardSubject.value);
    }

    return this.apiService.get<AccountingDashboardDto>('accounting/dashboard').pipe(
      tap(data => this.dashboardSubject.next(data))
    );
  }

  refreshDashboard(): Observable<AccountingDashboardDto> {
    this.dashboardSubject.next(null);
    return this.getDashboard();
  }

  getPostedOrders(params: OrderQueryParameters): Observable<PaginatedResult<GetOrderDto>> {

    params.orderStatusId = 6;

    return this.apiService.get<PaginatedResult<GetOrderDto>>(
      'orders/posted',
      { params: this.apiService.convertToHttpParams(params) }
    );
  }

  //TO BE REMOVED
  getRecentPostedOrders() {
    return of([
      { orderId: 1, poNumber: 1001, customer: 'Walmart', amount: 45000, shipDate: 'Apr 10', status: 'Pending Invoice' },
      { orderId: 2, poNumber: 1002, customer: 'Kroger', amount: 32000, shipDate: 'Apr 11', status: 'Pending Invoice' },
      { orderId: 3, poNumber: 1003, customer: 'Costco', amount: 18000, shipDate: 'Apr 12', status: 'Pending Invoice' }
    ]);
  }

  getReceivablesAging() {
    return of({
      current: 210000,
      days30: 35000,
      days60: 12000,
      days90: 4000
    });
  }

  getArAging(params: AgingQueryParameters): Observable<PaginatedResult<AgingCustomerGroupDto>> {
    return this.apiService.get<PaginatedResult<AgingCustomerGroupDto>>(
      'accounting/aging/ar',
      { params: this.apiService.convertToHttpParams(params) }
    );
  }

  getApAging(params: AgingQueryParameters): Observable<PaginatedResult<AgingCustomerGroupDto>> {
    return this.apiService.get<PaginatedResult<AgingCustomerGroupDto>>(
      'accounting/aging/ap',
      { params: this.apiService.convertToHttpParams(params) }
    );
  }

  getCommissions(): Observable<CommissionGroupDto[]> {
    return this.apiService.get<CommissionGroupDto[]>('accounting/commissions');
  }

  getVendorPayables(): Observable<VendorPayableGroupDto[]> {
    return this.apiService.get<VendorPayableGroupDto[]>('accounting/vendor-payables');
  }

  getReceivables(): Observable<ReceivableCustomerGroupDto[]> {
    return this.apiService.get<ReceivableCustomerGroupDto[]>('accounting/receivables');
  }

  updatePayableRow(orderProductId: number, dto: UpdatePayableRowDto): Observable<void> {
    return this.apiService.patch<void, UpdatePayableRowDto>(`accounting/payables/row/${orderProductId}`, dto);
  }

  batchPayVendor(dto: BatchPayVendorDto): Observable<void> {
    return this.apiService.post<void, BatchPayVendorDto>('accounting/payables/batch', dto);
  }

  updateReceivableRow(orderId: number, dto: UpdateReceivableRowDto): Observable<void> {
    return this.apiService.patch<void, UpdateReceivableRowDto>(`accounting/receivables/${orderId}`, dto);
  }

  batchReceiveCustomer(dto: BatchReceiveCustomerDto): Observable<void> {
    return this.apiService.post<void, BatchReceiveCustomerDto>('accounting/receivables/batch', dto);
  }

  getFinancialReport(params: FinancialQueryParameters): Observable<FinancialReportDto> {
    return this.apiService.get<FinancialReportDto>(
      'accounting/financial-reports',
      { params: this.apiService.convertToHttpParams(params) }
    );
  }

  getSalesPersonSummary(userId: string, dateFrom?: string | null, dateTo?: string | null): Observable<SalesPersonSummaryDto> {
    const params: Record<string, string> = {};
    if (dateFrom) params['dateFrom'] = dateFrom;
    if (dateTo) params['dateTo'] = dateTo;
    return this.apiService.get<SalesPersonSummaryDto>(
      `accounting/sales-people/${userId}/summary`,
      { params: this.apiService.convertToHttpParams(params) }
    );
  }

  getSalesPersonOrders(userId: string, p: SalesPersonOrderQueryParameters): Observable<PaginatedResult<SalesPersonOrderRowDto>> {
    return this.apiService.get<PaginatedResult<SalesPersonOrderRowDto>>(
      `accounting/sales-people/${userId}/orders`,
      { params: this.apiService.convertToHttpParams(p) }
    );
  }

  getSalesPersonTeamStats(): Observable<SalesPersonTeamStatsDto[]> {
    return this.apiService.get<SalesPersonTeamStatsDto[]>('accounting/sales-people/team-stats');
  }

  generateShipperConfirmation(dto: GenerateShipperConfirmationDto): Observable<GetDocumentInstanceDto> {
    return this.apiService.post<GetDocumentInstanceDto, GenerateShipperConfirmationDto>(
      'accounting/aging/generate-shipper-confirmation', dto
    );
  }

  sendShipperConfirmationEmail(dto: SendShipperConfirmationEmailDto): Observable<void> {
    return this.apiService.post<void, SendShipperConfirmationEmailDto>(
      'accounting/aging/send-shipper-confirmation', dto
    );
  }

  // Notification Recipients
  getNotificationRecipients(): Observable<GetAccountingNotificationRecipientDto[]> {
    return this.apiService.get<GetAccountingNotificationRecipientDto[]>('accounting-notification-recipients');
  }

  addNotificationRecipient(dto: CreateAccountingNotificationRecipientDto): Observable<{ id: number }> {
    return this.apiService.post<{ id: number }, CreateAccountingNotificationRecipientDto>('accounting-notification-recipients', dto);
  }

  removeNotificationRecipient(id: number): Observable<void> {
    return this.apiService.delete<void>(`accounting-notification-recipients/${id}`);
  }

  getAccountingEligibleUsers(): Observable<GetUserDto[]> {
    return this.apiService.get<GetUserDto[]>('users/accounting-eligible');
  }
}

// export class AccountingService {

//   private dashboardSubject = new BehaviorSubject<AccountingDashboardDto | null>(null);

//   dashboard$ = this.dashboardSubject.asObservable();

//   constructor(private apiService: ApiService) { }

//   getDashboard(): Observable<AccountingDashboardDto> {

//     // If already loaded return cached
//     if (this.dashboardSubject.value) {
//       return of(this.dashboardSubject.value);
//     }

//     // Dummy simulated backend response
//     const dummy: AccountingDashboardDto = {
//       pendingOrders: 17,
//       payablesDue: 128500,
//       receivablesDue: 210000,
//       pendingCommissions: 45000
//     };

//     return of(dummy).pipe(
//       delay(300), // simulate API latency
//       tap(data => this.dashboardSubject.next(data))
//     );
//   }

//   refreshDashboard(): Observable<AccountingDashboardDto> {
//     this.dashboardSubject.next(null);
//     return this.getDashboard();
//   }

//   getPostedOrders(params: OrderQueryParameters): Observable<PaginatedResult<GetOrderDto>> {

//     params.orderStatusId = 6;

//     return this.apiService.get<PaginatedResult<GetOrderDto>>(
//       `orders/posted`,
//       { params: this.apiService.convertToHttpParams(params) }
//     );
//   }

//   getRecentPostedOrders() {
//     return of([
//       { orderId: 1, poNumber: 1001, customer: 'Walmart', amount: 45000, shipDate: 'Apr 10', status: 'Pending Invoice' },
//       { orderId: 2, poNumber: 1002, customer: 'Kroger', amount: 32000, shipDate: 'Apr 11', status: 'Pending Invoice' },
//       { orderId: 3, poNumber: 1003, customer: 'Costco', amount: 18000, shipDate: 'Apr 12', status: 'Pending Invoice' }
//     ]);
//   }

//   getReceivablesAging() {
//     return of({
//       current: 210000,
//       days30: 35000,
//       days60: 12000,
//       days90: 4000
//     });
//   }
// }