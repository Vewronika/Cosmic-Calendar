import { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import { APP_CONFIG } from '@/services/config';
import type { Event } from '@/types/events';
import styles from './EventDetail.module.css';
import { eventService } from '../services/eventService';

function formatDate(value: string) {
  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return 'Time unavailable';
  }

  return date.toLocaleString(undefined, {
    dateStyle: 'full',
    timeStyle: 'short',
  });
}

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
    return (
      <div className={styles.statePanel} role="status" aria-live="polite">
        <span className={styles.loadingOrb} aria-hidden="true">✦</span>
        <strong>Finding the event</strong>
        <span>Loading its details...</span>
      </div>
    );
  }

  if (error) {
    return (
      <div className={styles.statePanel}>
        <p className={styles.errorMessage} role="alert">{error}</p>
        <Link to={APP_CONFIG.ROUTES.HOME} className={styles.backLink}>← Back to events</Link>
      </div>
    );
  }

  if (!event) {
    return (
      <div className={styles.statePanel}>
        <strong>Event details are not available.</strong>
        <Link to={APP_CONFIG.ROUTES.HOME} className={styles.backLink}>← Back to events</Link>
      </div>
    );
  }

  return (
    <article className={styles.detailPage}>
      <Link to={APP_CONFIG.ROUTES.HOME} className={styles.backLink}>
        <span aria-hidden="true">←</span> All upcoming events
      </Link>

      <header className={styles.detailHero}>
        <div className={styles.detailHeroCopy}>
          <span className={styles.eventType}><span aria-hidden="true">✧</span>{event.eventType}</span>
          <h1 className={styles.eventTitle}>{event.name}</h1>
          <p className={styles.heroSubtitle}>A moment to look up and reconnect with the night sky.</p>
        </div>
        <div className={styles.detailOrb} aria-hidden="true">
          <span className={styles.detailOrbCore}>✦</span>
          <span className={styles.detailOrbRing} />
        </div>
      </header>

      <div className={styles.detailGrid}>
        <section className={styles.infoCard} aria-labelledby="event-timing-heading">
          <div className={styles.cardHeading}>
            <span className={styles.cardIcon} aria-hidden="true">◷</span>
            <div>
              <span className={styles.cardEyebrow}>PLAN AHEAD</span>
              <h2 id="event-timing-heading">Event timing</h2>
            </div>
          </div>

          <dl className={styles.timeList}>
            <div className={styles.timeRow}>
              <dt>Starts</dt>
              <dd><time dateTime={event.startTime}>{formatDate(event.startTime)}</time></dd>
            </div>
            {event.endTime && (
              <div className={styles.timeRow}>
                <dt>Ends</dt>
                <dd><time dateTime={event.endTime}>{formatDate(event.endTime)}</time></dd>
              </div>
            )}
            {event.peakTime && (
              <div className={styles.timeRow}>
                <dt>Peak time</dt>
                <dd><time dateTime={event.peakTime}>{formatDate(event.peakTime)}</time></dd>
              </div>
            )}
          </dl>
          <p className={styles.timezoneNote}>Times are shown in your browser's local time zone.</p>
        </section>

        <section className={styles.descriptionCard} aria-labelledby="about-event-heading">
          <span className={styles.cardEyebrow}>THE STORY BEHIND IT</span>
          <h2 id="about-event-heading">About this event</h2>
          {event.description ? (
            <p>{event.description}</p>
          ) : (
            <p className={styles.mutedDescription}>There is no additional description for this event yet.</p>
          )}
        </section>
      </div>
    </article>
  );
}

export default EventDetail;
