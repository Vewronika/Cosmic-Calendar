import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import type { Event } from '@/types/events';
import { APP_CONFIG } from '@/services/config';
import styles from './EventList.module.css';
import { eventService } from '../services/eventService';

function formatEventDate(value: string) {
  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return { month: 'TBA', day: '—', year: '', timeLabel: 'Time to be confirmed' };
  }

  return {
    month: date.toLocaleDateString(undefined, { month: 'short' }).toUpperCase(),
    day: date.getDate().toString().padStart(2, '0'),
    year: date.getFullYear().toString(),
    timeLabel: `${date.toLocaleTimeString(undefined, { hour: '2-digit', minute: '2-digit' })} local time`,
  };
}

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

  return (
    <div className={styles.eventsPage}>
      <section className={styles.pageIntro}>
        <div className={styles.introCopy}>
          <span className={styles.eyebrow}><span aria-hidden="true">✦</span> THE OBSERVING CALENDAR</span>
          <h1>Look up.<br /><span>Something is happening.</span></h1>
          <p>Keep track of the celestial events worth stepping outside for.</p>
        </div>
        <div className={styles.skyIllustration} aria-hidden="true">
          <div className={`${styles.skyOrbit} ${styles.skyOrbitOuter}`} />
          <div className={`${styles.skyOrbit} ${styles.skyOrbitInner}`} />
          <div className={styles.skyPlanet} />
          <span className={styles.skySparkle}>✦</span>
          <span className={styles.skySmallStar}>·</span>
          <span className={styles.skyCaption}>THE NIGHT SKY</span>
        </div>
      </section>

      <section className={styles.eventsSection} aria-labelledby="events-heading">
        <div className={styles.sectionHeading}>
          <div>
            <span className={styles.sectionEyebrow}>WHAT'S AHEAD</span>
            <h2 id="events-heading">Upcoming events</h2>
          </div>
          {!isLoading && !error && (
            <span className={styles.eventCount}>
              {events.length} {events.length === 1 ? 'event' : 'events'}
            </span>
          )}
        </div>

        {isLoading && (
          <div className={styles.statePanel} role="status" aria-live="polite">
            <span className={styles.loadingOrb} aria-hidden="true">✦</span>
            <strong>Scanning the calendar</strong>
            <span>Loading upcoming cosmic events...</span>
          </div>
        )}

        {error && (
          <div className={`${styles.statePanel} ${styles.errorPanel}`} role="alert">
            <span className={styles.stateIcon} aria-hidden="true">!</span>
            <strong>We couldn't load the events</strong>
            <span>{error}</span>
          </div>
        )}

        {!isLoading && !error && events.length === 0 && (
          <div className={styles.statePanel}>
            <span className={styles.loadingOrb} aria-hidden="true">☾</span>
            <strong>It's quiet up there — for now.</strong>
            <span>No upcoming cosmic events were found. Check back later.</span>
          </div>
        )}

        {!isLoading && !error && events.length > 0 && (
          <div className={styles.eventsGrid}>
            {events.map((event) => {
              const date = formatEventDate(event.startTime);

              return (
                <Link
                  to={`${APP_CONFIG.ROUTES.EVENTS}/${event.eventId}`}
                  className={styles.eventCard}
                  key={event.eventId}
                >
                  <div className={styles.dateTile}>
                    <span>{date.month}</span>
                    <strong>{date.day}</strong>
                    <small>{date.year}</small>
                  </div>

                  <div className={styles.cardContent}>
                    <div className={styles.cardTopline}>
                      <span className={styles.eventType}><span aria-hidden="true">✧</span>{event.eventType}</span>
                      <span className={styles.cardArrow} aria-hidden="true">↗</span>
                    </div>
                    <h3>{event.name}</h3>
                    {event.description && <p className={styles.eventDescription}>{event.description}</p>}
                    <div className={styles.cardFooter}>
                      <span className={styles.eventTime}><span aria-hidden="true">◷</span>{date.timeLabel}</span>
                      <span className={styles.detailsLink}>Explore event <span aria-hidden="true">→</span></span>
                    </div>
                  </div>
                </Link>
              );
            })}
          </div>
        )}
      </section>
    </div>
  );
}

export default EventList;
