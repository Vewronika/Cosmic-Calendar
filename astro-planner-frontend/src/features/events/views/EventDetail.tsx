import { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import { APP_CONFIG } from '@/services/config';
import type { Event } from '@/types/events';
import styles from './EventDetail.module.css';
import { eventService } from '../services/eventService';

function EventDetail() {
  const { id } = useParams();
  const [event, setEvent] = useState<Event | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const controller = new AbortController();

    const loadEventDetail = async () => {
      setIsLoading(true);
      setError(null);
      setEvent(null);

      if (!id) {
        setError('No event ID was provided.');
        setIsLoading(false);
        return;
      }

      try {
        const data = await eventService.getEventById(id, controller.signal);
        setEvent(data);
      } catch (err: unknown) {
        if (controller.signal.aborted) return;

        setError(
          err instanceof Error
            ? err.message
            : 'An unexpected error occurred while loading this event.'
        );
      } finally {
        if (!controller.signal.aborted) {
          setIsLoading(false);
        }
      }
    };

    void loadEventDetail();

    return () => controller.abort();
  }, [id]);

  if (isLoading) {
    return <p className={styles.detailContainer} role="status">Loading event details...</p>;
  }

  if (error) {
    return (
      <div className={styles.detailContainer}>
        <p className={styles.errorMessage} role="alert">
          Failed to load event details: {error}
        </p>
        <Link to={APP_CONFIG.ROUTES.HOME} className={styles.backLink}>
          Back to cosmic events
        </Link>
      </div>
    );
  }

  if (!event) {
    return (
      <div className={styles.detailContainer}>
        <p>Event details are not available.</p>
        <Link to={APP_CONFIG.ROUTES.HOME} className={styles.backLink}>
          Back to cosmic events
        </Link>
      </div>
    );
  }

  return (
    <div className={styles.detailContainer}>
      <Link to={APP_CONFIG.ROUTES.HOME} className={styles.backLink}>
        Back to events
      </Link>

      <h1 className={styles.eventTitle}>{event.name}</h1>

      <p className={styles.infoRow}>
        <span className={styles.infoLabel}>Type:</span> {event.eventType}
      </p>

      <p className={styles.infoRow}>
        <span className={styles.infoLabel}>Start (local time):</span>
        <time dateTime={event.startTime}>
          {new Date(event.startTime).toLocaleString()}
        </time>
      </p>

      {event.endTime && (
        <p className={styles.infoRow}>
          <span className={styles.infoLabel}>End (local time):</span>
          <time dateTime={event.endTime}>
            {new Date(event.endTime).toLocaleString()}
          </time>
        </p>
      )}

      {event.peakTime && (
        <p className={styles.infoRow}>
          <span className={styles.infoLabel}>Peak observation (local time):</span>
          <time dateTime={event.peakTime}>
            {new Date(event.peakTime).toLocaleString()}
          </time>
        </p>
      )}

      {event.description && (
        <div className={styles.descriptionBox}>{event.description}</div>
      )}
    </div>
  );
}

export default EventDetail;
