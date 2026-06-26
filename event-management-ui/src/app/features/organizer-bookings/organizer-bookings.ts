import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { OrganizerBookingResponse } from '../../core/models/booking.models';
import { BookingService } from '../../core/services/booking.service';

@Component({
  selector: 'app-organizer-bookings',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './organizer-bookings.html',
  styleUrl: './organizer-bookings.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OrganizerBookings {
  private readonly bookingService = inject(BookingService);
  private readonly fb = inject(FormBuilder);

  protected readonly bookings = signal<OrganizerBookingResponse[]>([]);
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly successMessage = signal('');
  protected readonly selectedBookingId = signal<number | null>(null);

  protected readonly statuses = ['Confirmed', 'Postponed', 'Attended', 'Cancelled'];

  protected readonly form = this.fb.nonNullable.group({
    status: ['Confirmed', [Validators.required]],
    numberOfSeats: [1, [Validators.required, Validators.min(1), Validators.max(100)]],
    notes: [''],
  });

  protected readonly totalBookings = computed(() => this.bookings().length);
  protected readonly activeBookings = computed(
    () => this.bookings().filter((booking) => booking.status !== 'Cancelled').length
  );
  protected readonly postponedBookings = computed(
    () => this.bookings().filter((booking) => booking.status === 'Postponed').length
  );
  protected readonly totalSeats = computed(
    () => this.bookings().reduce((sum, booking) => sum + booking.numberOfSeats, 0)
  );

  constructor() {
    this.loadBookings();
  }

  protected loadBookings(): void {
    this.loading.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.bookingService.getOrganizerBookings().subscribe({
      next: (bookings) => {
        this.bookings.set(bookings);

        if (bookings.length === 0) {
          this.selectedBookingId.set(null);
          return;
        }

        const selected = this.selectedBookingId();
        const selectedExists = selected ? bookings.some((booking) => booking.id === selected) : false;
        const targetBooking = selectedExists
          ? bookings.find((booking) => booking.id === selected)
          : bookings[0];

        if (targetBooking) {
          this.selectBooking(targetBooking);
        }
      },
      error: (error) => {
        this.errorMessage.set(this.resolveApiErrorMessage(error, 'Unable to load organizer bookings.'));
      },
      complete: () => {
        this.loading.set(false);
      },
    });
  }

  protected selectBooking(booking: OrganizerBookingResponse): void {
    this.selectedBookingId.set(booking.id);
    this.successMessage.set('');
    this.errorMessage.set('');

    this.form.setValue({
      status: booking.status,
      numberOfSeats: booking.numberOfSeats,
      notes: booking.notes ?? '',
    });
  }

  protected saveChanges(): void {
    if (this.form.invalid || this.saving()) {
      this.form.markAllAsTouched();
      return;
    }

    const bookingId = this.selectedBookingId();
    if (!bookingId) {
      this.errorMessage.set('Select a booking to update.');
      return;
    }

    const value = this.form.getRawValue();
    this.saving.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.bookingService
      .manageBooking(bookingId, {
        status: value.status,
        numberOfSeats: value.numberOfSeats,
        notes: value.notes?.trim() ? value.notes.trim() : '',
      })
      .subscribe({
        next: (updated) => {
          this.bookings.update((bookings) =>
            bookings.map((booking) => (booking.id === updated.id ? updated : booking))
          );
          this.selectBooking(updated);
          this.successMessage.set('Booking updated successfully.');
        },
        error: (error) => {
          this.errorMessage.set(this.resolveApiErrorMessage(error, 'Could not update booking.'));
        },
        complete: () => {
          this.saving.set(false);
        },
      });
  }

  protected selectedBooking(): OrganizerBookingResponse | undefined {
    const selectedId = this.selectedBookingId();
    return this.bookings().find((booking) => booking.id === selectedId);
  }

  private resolveApiErrorMessage(error: unknown, fallback: string): string {
    const maybeError = error as {
      error?: {
        message?: string;
        title?: string;
        errors?: Record<string, string[]>;
      };
    };

    if (maybeError?.error?.message) {
      return maybeError.error.message;
    }

    if (maybeError?.error?.errors) {
      const validationMessages = Object.values(maybeError.error.errors)
        .reduce((all, messages) => all.concat(messages), [] as string[])
        .filter((message) => !!message);

      if (validationMessages.length > 0) {
        return validationMessages.join(' ');
      }
    }

    if (maybeError?.error?.title) {
      return maybeError.error.title;
    }

    return fallback;
  }
}
