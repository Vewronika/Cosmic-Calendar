import { Routes, Route } from 'react-router-dom';
import './App.css';
import Navbar from './components/NavigationBar';
import EventList from './views/EventList';
import EventDetail from './views/EventDetail';
import StarCatalog from './views/StarCatalog';
import Profile from './views/Profile';
import Login from './views/Login';
import ProtectedRoute from './components/ProtectedRoute';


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
        <Route 
          path="/profile" 
          element={
            <ProtectedRoute>
              <Profile />
            </ProtectedRoute>
          } 
        />      
        <Route path="/login" element={<Login />} />
      </Routes>
    </div>
  );
}

export default App;