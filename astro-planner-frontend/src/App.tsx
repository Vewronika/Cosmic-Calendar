import { Routes, Route, Link } from 'react-router-dom';
import { APP_CONFIG } from './services/config';
import './App.css';
import Navbar from './components/NavigationBar';
import EventList from './features/events/views/EventList';
import EventDetail from './features/events/views/EventDetail';
import StarCatalog from './features/stars/views/StarCatalog';
import Profile from './features/user-profile/views/Profile';
import Login from './features/authentication/views/Login';
import ProtectedRoute from './components/ProtectedRoute';
import Register from './features/authentication/views/Register';

function App() {
  return (
    <div>
      <header className="hero-header">
        <div className="header-text">
          <img src="/cat.avif" alt="AstroPlanner logo" className="corner-image" />
          <h1>Upcoming Events</h1>
          <p>What's happening in the sky, near you</p>
        </div>
        <Navbar />
      </header>

      <Routes>
        <Route path={APP_CONFIG.ROUTES.HOME} element={<EventList />} />
        <Route path={`${APP_CONFIG.ROUTES.EVENTS}/:id`} element={<EventDetail />} />
        <Route path={APP_CONFIG.ROUTES.STARS} element={<StarCatalog />} />
        <Route
          path={APP_CONFIG.ROUTES.PROFILE}
          element={
            <ProtectedRoute>
              <Profile />
            </ProtectedRoute>
          }
        />
        <Route path={APP_CONFIG.ROUTES.LOGIN} element={<Login />} />
        <Route path={APP_CONFIG.ROUTES.REGISTER} element={<Register />} />
        <Route
          path="*"
          element={
            <div className="page-placeholder">
              <h2>Page not found</h2>
              <p>This page doesn't exist or may have moved.</p>
              <Link to={APP_CONFIG.ROUTES.HOME}>Back to upcoming events</Link>
            </div>
          }
        />
      </Routes>
    </div>
  );
}

export default App;
