import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOrderDocumentDto } from 'src/DTOs/orders/orderDocument/createOrderDocumentDto';
import { GetOrderDocumentDto } from 'src/DTOs/orders/orderDocument/getOrderDocumentDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OrderDocumentService {
  private readonly path = 'OrderDocuments';

  constructor(private apiService: ApiService) { }

  getAllOrderDocuments(): Observable<GetOrderDocumentDto[]> {
    return this.apiService.get<GetOrderDocumentDto[]>(this.path);
  }

  createOrderDocument(orderDocument: CreateOrderDocumentDto): Observable<void> {
    return this.apiService.post<void, CreateOrderDocumentDto>(this.path, orderDocument);
  }

  deleteOrderDocument(orderId: number, documentId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${orderId}/${documentId}`);
  }
}