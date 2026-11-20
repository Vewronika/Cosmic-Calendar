import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import type { Event } from '@/types/events';
import { APP_CONFIG } from '@/services/config';
import styles from './EventList.module.css';
import { eventService } from '../services/eventService';

function EventList() {
  const [events, setEvents] = useState<Event[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const controller = new AbortController();

    const loadEvents = async () => {
      setIsLoading(true);
      setError(null);

      try {
        const data = await eventService.getAllEvents(controller.signal);
        setEvents(data);
      } catch (err: unknown) {
        if (controller.signal.aborted) return;

        setError(
          err instanceof Error
            ? err.message
            : 'An unexpected error occurred while loading events.'
        );
      } finally {
        if (!controller.signal.aborted) {
          setIsLoading(false);
        }
      }
    };

    void loadEvents();

    return () => controller.abort();
  }, []);

  if (isLoading) {
    return (
      <div className={styles.statusMessage} role="status" aria-live="polite">
        Loading upcoming cosmic events...
      </div>
    );
  }

  if (error) {
    return (
      <div className={`${styles.statusMessage} ${styles.errorMessage}`} role="alert">
        Failed to load cosmic events: {error}
      </div>
    );
  }

  if (events.length === 0) {
    return (
      <div className={styles.statusMessage}>
        No upcoming cosmic events were found.
      </div>
    );
  }

  return (
    <div className={styles.eventsList}>
      {events.map((event) => (
        <Link
          to={`${APP_CONFIG.ROUTES.EVENTS}/${event.eventId}`}
          className={styles.eventCard}
          key={event.eventId}
        >
          <h3>{event.name}</h3>
          <p>
            <time dateTime={event.startTime}>
              {new Date(event.startTime).toLocaleString()}
            </time>
          </p>
          {event.description && <p>{event.description}</p>}
        </Link>
      ))}
    </div>
  );
}

export default EventList;
