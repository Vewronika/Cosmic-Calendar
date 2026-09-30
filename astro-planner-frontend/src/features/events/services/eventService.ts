import { apiFetch } from '@/services/api';
import { APP_CONFIG } from '@/services/config';
import type { Event } from '@/types/events';

export const eventService = {
  async getAllEvents(): Promise<Event[]> {
    return apiFetch<Event[]>(APP_CONFIG.API.ENDPOINTS.EVENTS, {
      method: 'GET'
    });
  },

    async getEventById(id: string): Promise<Event> {
    return apiFetch<Event>(`${APP_CONFIG.API.ENDPOINTS.EVENTS}/${id}`, {
      method: 'GET'
    });
  }
};
