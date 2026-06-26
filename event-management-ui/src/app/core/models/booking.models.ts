export interface CreateBookingRequest {
  eventId: number;
  numberOfSeats: number;
  notes?: string;
}

export interface BookingResponse {
  id: number;
  userId: number;
  eventId: number;
  status: string;
  numberOfSeats: number;
  notes?: string;
  createdAt: string;
  updatedAt: string;
}

export interface ManageBookingRequest {
  status?: string;
  numberOfSeats?: number;
  notes?: string;
}

export interface OrganizerBookingResponse extends BookingResponse {
  username: string;
  userEmail: string;
  eventTitle: string;
}
