import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { retry } from 'rxjs/operators';

import {
  BookingResponse,
  CreateBookingRequest,
  ManageBookingRequest,
  OrganizerBookingResponse,
} from '../models/booking.models';

@Injectable({
  providedIn: 'root',
})
export class BookingService {
  private readonly apiBaseUrl = 'https://localhost:5001/api/bookings';

  constructor(private readonly http: HttpClient) {}

  createBooking(payload: CreateBookingRequest): Observable<BookingResponse> {
    return this.http.post<BookingResponse>(this.apiBaseUrl, payload);
  }

  getUserBookings(): Observable<BookingResponse[]> {
    return this.http.get<BookingResponse[]>(`${this.apiBaseUrl}/user`).pipe(
      retry({ count: 2, delay: (error, count) => new Promise(resolve => setTimeout(resolve, count * 500)) })
    );
  }

  getOrganizerBookings(): Observable<OrganizerBookingResponse[]> {
    return this.http.get<OrganizerBookingResponse[]>(`${this.apiBaseUrl}/organizer`).pipe(
      retry({ count: 1, delay: (error, count) => new Promise(resolve => setTimeout(resolve, count * 400)) })
    );
  }

  manageBooking(bookingId: number, payload: ManageBookingRequest): Observable<OrganizerBookingResponse> {
    return this.http.put<OrganizerBookingResponse>(`${this.apiBaseUrl}/${bookingId}/manage`, payload);
  }

  cancelBooking(bookingId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiBaseUrl}/${bookingId}`);
  }
}
