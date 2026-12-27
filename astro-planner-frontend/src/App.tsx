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
    <div className="appShell">
      <Navbar />

      <main className="appMain">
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
              <section className="notFoundPage">
                <span className="notFoundCode">404 / OFF COURSE</span>
                <h1>This page is out of orbit.</h1>
                <p>The address may be incorrect, or the page may have moved.</p>
                <Link className="notFoundLink" to={APP_CONFIG.ROUTES.HOME}>
                  Return to the event calendar <span aria-hidden="true">→</span>
                </Link>
              </section>
            }
          />
        </Routes>
      </main>

      <footer className="siteFooter">
        <span className="footerMark" aria-hidden="true">✦</span>
        <span>ASTROPLANNER</span>
        <span aria-hidden="true">·</span>
        <span>Keep looking up.</span>
      </footer>
    </div>
  );
}

export default App;
