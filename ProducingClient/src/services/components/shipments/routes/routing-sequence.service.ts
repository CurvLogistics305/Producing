import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateRoutingSequenceDto } from 'src/DTOs/shipments/routes/routingSequence/createRoutingSequenceDto';
import { GetRoutingSequenceDto } from 'src/DTOs/shipments/routes/routingSequence/getRoutingSequenceDto';
import { UpdateRoutingSequenceDto } from 'src/DTOs/shipments/routes/routingSequence/updateRoutingSequenceDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class RoutingSequenceService {
  private readonly path = 'RoutingSequences';

  constructor(private apiService: ApiService) { }

  getRoutingSequenceById(routingSequenceId: number): Observable<GetRoutingSequenceDto> {
    return this.apiService.getById<GetRoutingSequenceDto>(`${this.path}`, routingSequenceId);
  }

  getAllRoutingSequences(): Observable<GetRoutingSequenceDto[]> {
    return this.apiService.get<GetRoutingSequenceDto[]>(this.path);
  }

  createRoutingSequence(routingSequence: CreateRoutingSequenceDto): Observable<void> {
    return this.apiService.post<void, CreateRoutingSequenceDto>(this.path, routingSequence);
  }

  updateRoutingSequence(routingSequenceId: number, routingSequence: UpdateRoutingSequenceDto): Observable<void> {
    return this.apiService.put<void, UpdateRoutingSequenceDto>(`${this.path}/${routingSequenceId}`, routingSequence);
  }

  deleteRoutingSequence(routingSequenceId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${routingSequenceId}`);
  }
}
