import { Routes, Route } from 'react-router-dom';
import './App.css';
import Navbar from './NavigationBar';
import EventList from './EventList';
import EventDetail from './EventDetail';
import StarCatalog from './StarCatalog';
import Profile from './Profile';

function App() {
  return (
    <div>
      <header className="hero-header">
        <div className="header-text">
          <img src="/cat.avif" alt="logo" className="corner-image" />
          <h1>Upcoming Events</h1>
          <p>What's happening in the sky, near you</p>
        </div>
        <Navbar />
      </header>

      <Routes>
        <Route path="/" element={<EventList />} />
        <Route path="/events/:id" element={<EventDetail />} />
        <Route path="/stars" element={<StarCatalog />} />
        <Route path="/profile" element={<Profile />} />
      </Routes>
    </div>
  );
}

export default App;