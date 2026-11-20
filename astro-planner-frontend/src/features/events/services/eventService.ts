import { apiFetch } from '@/services/api';
import { APP_CONFIG } from '@/services/config';
import type { Event } from '@/types/events';

export const eventService = {
  async getAllEvents(signal?: AbortSignal): Promise<Event[]> {
    return apiFetch<Event[]>(APP_CONFIG.API.ENDPOINTS.EVENTS, {
      method: 'GET',
      signal,
    });
  },

  async getEventById(id: string, signal?: AbortSignal): Promise<Event> {
    return apiFetch<Event>(`${APP_CONFIG.API.ENDPOINTS.EVENTS}/${id}`, {
      method: 'GET',
      signal,
    });
  },
};
