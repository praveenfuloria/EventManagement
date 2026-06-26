import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { EventService } from '../../core/services/event.service';

@Component({
  selector: 'app-admin-event-create',
  imports: [ReactiveFormsModule],
  templateUrl: './admin-event-create.html',
  styleUrl: './admin-event-create.css',
})
export class AdminEventCreate {
  private readonly fb = inject(FormBuilder);

  protected readonly form = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.minLength(3)]],
    description: [''],
    startDate: ['', [Validators.required]],
    endDate: ['', [Validators.required]],
    location: [''],
    maxAttendees: [null as number | null],
  });

  protected submitting = false;
  protected message = '';
  protected errorMessage = '';

  constructor(
    private readonly eventService: EventService
  ) {}

  protected submit(): void {
    if (this.form.invalid || this.submitting) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const payload = {
      title: value.title,
      description: value.description || undefined,
      startDate: new Date(value.startDate).toISOString(),
      endDate: new Date(value.endDate).toISOString(),
      location: value.location || undefined,
      maxAttendees: value.maxAttendees,
    };

    this.submitting = true;
    this.message = '';
    this.errorMessage = '';

    this.eventService.createEvent(payload).subscribe({
      next: () => {
        this.message = 'Event created successfully.';
        this.form.reset({
          title: '',
          description: '',
          startDate: '',
          endDate: '',
          location: '',
          maxAttendees: null,
        });
      },
      error: (error) => {
        this.errorMessage = error?.error?.message ?? 'Could not create event.';
      },
      complete: () => {
        this.submitting = false;
      },
    });
  }
}
