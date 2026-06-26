export interface EventFilter {
  search?: string;
  location?: string;
  status?: string;
  startFrom?: string;
  startTo?: string;
  organizerId?: number;
}

export interface CreateEventRequest {
  title: string;
  description?: string;
  startDate: string;
  endDate: string;
  location?: string;
  maxAttendees?: number | null;
}

export interface UpdateEventRequest {
  title?: string;
  description?: string;
  startDate?: string;
  endDate?: string;
  location?: string;
  maxAttendees?: number | null;
  status?: string;
}

export interface EventResponse {
  id: number;
  title: string;
  description?: string;
  startDate: string;
  endDate: string;
  location?: string;
  maxAttendees?: number | null;
  currentAttendees: number;
  organizerId?: number | null;
  status: string;
  createdAt: string;
  updatedAt: string;
}
