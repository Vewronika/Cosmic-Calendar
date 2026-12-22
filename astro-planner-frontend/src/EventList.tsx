import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';

interface EventDto {
  eventId: number;
  name: string;
  description: string | null;
  startTime: string;
}

function EventList() {
  const [events, setEvents] = useState<EventDto[]>([]);

  useEffect(() => {
    fetch('http://localhost:5161/api/events')
      .then(response => response.json())
      .then(data => setEvents(data))
      .catch(error => console.error('Fetch failed:', error));
  }, []);

  return (
    <div className="events-list">
      {events.map(event => (
        <Link to={`/events/${event.eventId}`} className="event-card" key={event.eventId}>
          <h3>{event.name}</h3>
          <p>{event.startTime}</p>
          {event.description && <p>{event.description}</p>}
        </Link>
      ))}
    </div>
  );
}

export default EventList;