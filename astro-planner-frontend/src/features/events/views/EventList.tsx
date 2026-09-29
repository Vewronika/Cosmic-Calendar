import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import type { Event } from '@/types/events';
import { APP_CONFIG } from '@/services/config'; 
import styles from './EventList.module.css';
import { eventService } from '../services/eventService';

function EventList() {
  const [events, setEvents] = useState<Event[]>([]);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const loadEvents = async () => {
      try {
        const data = await eventService.getAllEvents();
        setEvents(data);
      } catch (err: any) {
        setError(err.message);
      }
    };

    loadEvents();
  }, []);

  if (error) {
    return (
      <div className={styles.eventsList} style={{ textAlign: 'center', color: '#ff6b6b' }}>
        <p>Failed to synchronize cosmic timeline data: {error}</p>
      </div>
    );
  }

  return (
    <div className={styles.eventsList}>
      {events.map(event => (
        <Link 
          to={`${APP_CONFIG.ROUTES.EVENTS}/${event.eventId}`} 
          className={styles.eventCard} 
          key={event.eventId}>

          <h3>{event.name}</h3>
          <p>{new Date(event.startTime).toLocaleString()}</p>
          {event.description && <p>{event.description}</p>}
        </Link>
      ))}
    </div>
  );
}

export default EventList;