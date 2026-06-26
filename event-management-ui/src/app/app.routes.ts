import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { organizerGuard } from './core/guards/organizer.guard';
import { AdminEventCreate } from './features/admin-event-create/admin-event-create';
import { Booking } from './features/booking/booking';
import { EventList } from './features/event-list/event-list';
import { Login } from './features/login/login';
import { OrganizerBookings } from './features/organizer-bookings/organizer-bookings';
import { Register } from './features/register/register';

export const routes: Routes = [
	{ path: '', pathMatch: 'full', redirectTo: 'events' },
	{ path: 'login', component: Login },
	{ path: 'register', component: Register },
	{ path: 'events', component: EventList, canActivate: [authGuard] },
	{ path: 'bookings', component: Booking, canActivate: [authGuard] },
	{ path: 'organizer/bookings', component: OrganizerBookings, canActivate: [organizerGuard] },
	{ path: 'admin/events/create', component: AdminEventCreate, canActivate: [organizerGuard] },
	{ path: '**', redirectTo: 'events' },
];
