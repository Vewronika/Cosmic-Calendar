import { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';

interface EventDto {
  eventId: number;
  name: string;
  description: string | null;
  eventType: number;
  startTime: string;
  endTime: string | null;
  peakTime: string | null;
}

function EventDetail() {
  const { id } = useParams();
  const [event, setEvent] = useState<EventDto | null>(null);

  useEffect(() => {
    fetch(`http://localhost:5161/api/events/${id}`)
      .then(response => response.json())
      .then(data => setEvent(data))
      .catch(error => console.error('Fetch failed:', error));
  }, [id]);

  if (!event) return <p>Loading...</p>;

  return (
    <div className="event-detail">
      <Link to="/">← Back to events</Link>
      <h1>{event.name}</h1>
      <p>Type: {event.eventType}</p>
      <p>Start: {event.startTime}</p>
      {event.endTime && <p>End: {event.endTime}</p>}
      {event.peakTime && <p>Peak: {event.peakTime}</p>}
      {event.description && <p>{event.description}</p>}
    </div>
  );
}

export default EventDetail;