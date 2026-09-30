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

  useEffect(() => {
    if (!id) return;

    const loadEventDetail = async () => {
      try {
        const data = await eventService.getEventById(id);
        setEvent(data);
      } catch (err: any) {
        setError(err.message);
      }
    };

    loadEventDetail();
  }, [id]);

    if (error) {
    return (
      <div className={styles.detailContainer} style={{ textAlign: 'center', color: '#ff6b6b' }}>
        <p>Failed to load event details: {error}</p>
        <Link to={APP_CONFIG.ROUTES.HOME} className={styles.backLink} style={{ marginTop: '1rem' }}>
          Back to cosmic timeline
        </Link>
      </div>
    );
  }

  if (!event) return <p className={styles.detailContainer}>Loading event specifications...</p>;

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
        <span className={styles.infoLabel}>Start:</span> {new Date(event.startTime).toLocaleString()}
      </p>
      
      {event.endTime && (
        <p className={styles.infoRow}>
          <span className={styles.infoLabel}>End:</span> {new Date(event.endTime).toLocaleString()}
        </p>
      )}
      
      {event.peakTime && (
        <p className={styles.infoRow}>
          <span className={styles.infoLabel}>Peak Observation:</span> {new Date(event.peakTime).toLocaleString()}
        </p>
      )}
      
      {event.description && (
        <div className={styles.descriptionBox}>
          {event.description}
        </div>
      )}
    </div>
  );
}

export default EventDetail;