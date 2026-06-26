import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { retry } from 'rxjs/operators';

import { CreateEventRequest, EventFilter, EventResponse, UpdateEventRequest } from '../models/event.models';

@Injectable({
  providedIn: 'root',
})
export class EventService {
  private readonly apiBaseUrl = 'https://localhost:5001/api/events';

  constructor(private readonly http: HttpClient) {}

  getEvents(filter?: EventFilter): Observable<EventResponse[]> {
    let params = new HttpParams();

    if (filter?.search) params = params.set('search', filter.search);
    if (filter?.location) params = params.set('location', filter.location);
    if (filter?.status) params = params.set('status', filter.status);
    if (filter?.startFrom) params = params.set('startFrom', filter.startFrom);
    if (filter?.startTo) params = params.set('startTo', filter.startTo);
    if (typeof filter?.organizerId === 'number') params = params.set('organizerId', filter.organizerId);

    return this.http.get<EventResponse[]>(this.apiBaseUrl, { params }).pipe(
      retry({ count: 2, delay: (error, count) => new Promise(resolve => setTimeout(resolve, count * 500)) })
    );
  }

  createEvent(payload: CreateEventRequest): Observable<EventResponse> {
    return this.http.post<EventResponse>(this.apiBaseUrl, payload);
  }

  getMyEvents(): Observable<EventResponse[]> {
    return this.http.get<EventResponse[]>(`${this.apiBaseUrl}/organizer/my-events`).pipe(
      retry({ count: 1, delay: (error, count) => new Promise(resolve => setTimeout(resolve, count * 400)) })
    );
  }

  updateEvent(eventId: number, payload: UpdateEventRequest): Observable<EventResponse> {
    return this.http.put<EventResponse>(`${this.apiBaseUrl}/${eventId}`, payload);
  }
}
