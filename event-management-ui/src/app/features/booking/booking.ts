import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { catchError, finalize, forkJoin, map, of } from 'rxjs';

import { BookingResponse } from '../../core/models/booking.models';
import { BookingService } from '../../core/services/booking.service';
import { EventService } from '../../core/services/event.service';

interface BookingViewModel extends BookingResponse {
  eventTitle: string;
}

@Component({
  selector: 'app-booking',
  imports: [CommonModule],
  templateUrl: './booking.html',
  styleUrl: './booking.css',
})
export class Booking implements OnInit {
  protected bookings: BookingViewModel[] = [];
  protected loading = false;
  protected errorMessage = '';
  protected actionMessage = '';
  protected cancellingBookingId: number | null = null;

  constructor(
    private readonly bookingService: BookingService,
    private readonly eventService: EventService,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadBookings();
  }

  protected loadBookings(): void {
    this.loading = true;
    this.errorMessage = '';

    forkJoin({
      bookings: this.bookingService.getUserBookings(),
      events: this.eventService.getEvents(),
    })
      .pipe(
        catchError((error) => {
          this.errorMessage = error?.error?.message ?? 'Unable to load bookings. Please refresh.';
          this.cdr.markForCheck();
          return of({ bookings: [] as BookingResponse[], events: [] });
        }),
        map(({ bookings, events }) => {
          const eventNameMap = new Map(events.map((e) => [e.id, e.title]));
          return bookings.map((booking) => ({
            ...booking,
            eventTitle: eventNameMap.get(booking.eventId) ?? `Event #${booking.eventId}`,
          }));
        }),
        finalize(() => {
          this.loading = false;
          this.cdr.markForCheck();
        })
      )
      .subscribe({
        next: (bookings) => {
          this.bookings = bookings;
          this.cdr.markForCheck();
        },
      });
  }

  protected canCancel(booking: BookingViewModel): boolean {
    return booking.status.toLowerCase() !== 'cancelled';
  }

  protected cancelBooking(booking: BookingViewModel): void {
    if (this.cancellingBookingId !== null) {
      return;
    }

    this.cancellingBookingId = booking.id;
    this.actionMessage = '';
    this.errorMessage = '';

    this.bookingService.cancelBooking(booking.id).subscribe({
      next: () => {
        this.bookings = this.bookings.filter((current) => current.id !== booking.id);
        this.actionMessage = `Booking #${booking.id} cancelled successfully.`;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.errorMessage = error?.error?.message ?? 'Could not cancel booking.';
        this.cdr.markForCheck();
      },
      complete: () => {
        this.cancellingBookingId = null;
        this.cdr.markForCheck();
      },
    });
  }
}
