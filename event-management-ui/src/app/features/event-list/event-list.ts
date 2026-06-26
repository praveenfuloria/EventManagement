import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { catchError, finalize, forkJoin, map, of } from 'rxjs';
import { Router } from '@angular/router';

import { EventResponse } from '../../core/models/event.models';
import { AuthService } from '../../core/services/auth.service';
import { BookingService } from '../../core/services/booking.service';
import { EventService } from '../../core/services/event.service';

@Component({
  selector: 'app-event-list',
  imports: [CommonModule],
  templateUrl: './event-list.html',
  styleUrl: './event-list.css',
})
export class EventList implements OnInit {
  protected events: EventResponse[] = [];
  protected loading = false;
  protected errorMessage = '';
  protected bookingMessage = '';
  protected eventActionMessage = '';
  protected seatDrafts: Record<number, number | null> = {};
  protected eventActionInProgress: Record<number, boolean> = {};

  constructor(
    private readonly eventService: EventService,
    private readonly bookingService: BookingService,
    private readonly authService: AuthService,
    private readonly router: Router,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadEvents();
  }

  protected canBook(): boolean {
    return this.isAttendee();
  }

  protected isAttendee(): boolean {
    return this.authService.getRole() === 'Attendee';
  }

  protected isOrganizer(): boolean {
    return this.authService.isOrganizer();
  }

  protected goToBookings(): void {
    void this.router.navigate(['/bookings']);
  }

  protected goToOrganizerBookings(): void {
    void this.router.navigate(['/organizer/bookings']);
  }

  protected goToCreateEvent(): void {
    void this.router.navigate(['/admin/events/create']);
  }

  protected canManageEvent(event: EventResponse): boolean {
    const currentUserId = this.authService.getUserId();
    return this.isOrganizer() && currentUserId !== null && event.organizerId === currentUserId;
  }

  protected canEditSeats(event: EventResponse): boolean {
    const status = event.status.toLowerCase();
    return this.canManageEvent(event) && status !== 'cancelled';
  }

  protected canCancelEvent(event: EventResponse): boolean {
    return this.canManageEvent(event) && event.status.toLowerCase() !== 'cancelled';
  }

  protected seatDraftValue(event: EventResponse): number {
    const draft = this.seatDrafts[event.id];
    const fallback = event.maxAttendees ?? Math.max(event.currentAttendees, 1);
    return draft ?? fallback;
  }

  protected updateSeatDraft(eventId: number, value: string): void {
    const parsed = Number(value);
    this.seatDrafts[eventId] = Number.isFinite(parsed) && parsed > 0 ? Math.floor(parsed) : null;
  }

  protected saveSeats(event: EventResponse): void {
    const nextMaxAttendees = this.seatDrafts[event.id];
    if (!nextMaxAttendees || nextMaxAttendees < event.currentAttendees) {
      this.eventActionMessage = `Seats must be at least ${event.currentAttendees} for ${event.title}.`;
      return;
    }

    this.setEventActionInProgress(event.id, true);
    this.eventActionMessage = '';

    this.eventService.updateEvent(event.id, { maxAttendees: nextMaxAttendees }).subscribe({
      next: (updated) => {
        this.events = this.events.map((current) => (current.id === updated.id ? updated : current));
        this.seatDrafts[updated.id] = updated.maxAttendees ?? nextMaxAttendees;
        this.eventActionMessage = `Seats updated for ${updated.title}.`;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.eventActionMessage = error?.error?.message ?? 'Could not update seats.';
        this.cdr.markForCheck();
      },
      complete: () => this.setEventActionInProgress(event.id, false),
    });
  }

  protected cancelEvent(event: EventResponse): void {
    this.setEventActionInProgress(event.id, true);
    this.eventActionMessage = '';

    this.eventService.updateEvent(event.id, { status: 'Cancelled' }).subscribe({
      next: (updated) => {
        this.events = this.events.map((current) => (current.id === updated.id ? updated : current));
        this.eventActionMessage = `${updated.title} has been cancelled.`;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.eventActionMessage = error?.error?.message ?? 'Could not cancel event.';
        this.cdr.markForCheck();
      },
      complete: () => this.setEventActionInProgress(event.id, false),
    });
  }

  protected isEventActionInProgress(eventId: number): boolean {
    return !!this.eventActionInProgress[eventId];
  }

  protected bookEvent(eventId: number): void {
    this.bookingMessage = '';

    this.bookingService.createBooking({ eventId, numberOfSeats: 1 }).subscribe({
      next: () => {
        this.bookingMessage = 'Booking created successfully.';
        this.loadEvents();
        void this.router.navigate(['/bookings']);
      },
      error: (error) => {
        this.bookingMessage = error?.error?.message ?? 'Could not create booking.';
      },
    });
  }

  protected loadEvents(): void {
    this.loading = true;
    this.errorMessage = '';
    this.eventActionMessage = '';

    const source$ = this.isOrganizer()
      ? forkJoin({
          events: this.eventService.getEvents(),
          ownEvents: this.eventService.getMyEvents().pipe(catchError(() => of([] as EventResponse[]))),
        }).pipe(
          map(({ events, ownEvents }) => {
            const ownEventIds = new Set(ownEvents.map((event) => event.id));
            const currentUserId = this.authService.getUserId();
            return events.map((event) =>
              ownEventIds.has(event.id) && currentUserId !== null
                ? { ...event, organizerId: currentUserId }
                : event
            );
          })
        )
      : this.eventService.getEvents();

    source$
      .pipe(finalize(() => {
        this.loading = false;
        this.cdr.markForCheck();
      }))
      .subscribe({
        next: (events) => {
          this.events = events;
          this.seatDrafts = events.reduce<Record<number, number | null>>((acc, event) => {
            acc[event.id] = event.maxAttendees ?? Math.max(event.currentAttendees, 1);
            return acc;
          }, {});
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.errorMessage = error?.error?.message ?? 'Failed to load events.';
          this.cdr.markForCheck();
        },
      });
  }

  private setEventActionInProgress(eventId: number, inProgress: boolean): void {
    this.eventActionInProgress[eventId] = inProgress;
    this.cdr.markForCheck();
  }
}
