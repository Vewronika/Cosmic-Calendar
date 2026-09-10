import { useState, useEffect } from 'react';
import heroImg from './assets/hero.png'
import reactLogo from './assets/react.svg'
import viteLogo from './assets/vite.svg'
import './App.css'

interface SpaceObjectDto {
  spaceObjectId: number;
  spaceObjectName: string;
  objectType: number;
  magnitude: number | null;
  diameter: number | null;
  mass: number | null;
  rightAscension: number | null;
  declination: number | null;
}

interface EventObjectDto {
  eventObjectId: number;
  eventId: number;
  spaceObjectId: number | null;
  spaceObjectName: string | null;
  azimuthAtPeak: number | null;
  altitudeAtPeak: number | null;
  magnitudeAtPeak: number | null;
}

interface EventDto {
  eventId: number;
  name: string;
  description: string | null;
  eventType: number;
  startTime: string;
  endTime: string | null;
  peakTime: string | null;
  eventObjects: EventObjectDto[];
}




function App() {
  const [events, setEvents] = useState<EventDto[]>([]);

  useEffect(() => {
    fetch('http://localhost:5161/api/events')
      .then(response => response.json())
      .then(data => setEvents(data));
  }, []);

  return (
    <div>
      <h1>Upcoming Events</h1>
      <ul>
        {events.map((event, index) => (
          <li key={index}>
            {event.name} — {event.startTime}
          </li>
        ))}
      </ul>
    </div>
  );
}

export default App;
