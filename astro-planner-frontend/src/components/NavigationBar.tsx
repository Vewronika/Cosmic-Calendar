import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../features/authentication/context/AuthContext'; 

function Navbar() {
  const { user, logout } = useAuth();
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const toggleMenu = () => setIsMenuOpen(!isMenuOpen);
  const closeMenu = () => setIsMenuOpen(false);

  return (
    <nav className="navbar-container">
      <Link to="/" className="brand-logo" onClick={closeMenu}>🌌 AstroPlanner</Link>

      <div className="menu-wrapper">
        <button className="menu-trigger-btn" onClick={toggleMenu}>
          {user ? `🧑‍🚀 ${user.name} ▾` : 'Menu ☰'}
        </button>

        {isMenuOpen && (
          <div className="dropdown-menu-card">
            <Link to="/" onClick={closeMenu}>Feed</Link>
            <Link to="/stars" onClick={closeMenu}>Star Catalog</Link>
            
            {user ? (
              <>
                <Link to="/profile" onClick={closeMenu}>My Profile</Link>
                <hr className="menu-divider" />
                <button 
                  onClick={() => { logout(); closeMenu(); }} 
                  className="dropdown-logout-btn"
                >
                  Log Out
                </button>
              </>
            ) : (
              <>
                <hr className="menu-divider" />
                <Link to="/login" onClick={closeMenu}>Sign In</Link>
                <Link to="/register" onClick={closeMenu}>Create Account</Link>
              </>
            )}
          </div>
        )}
      </div>
    </nav>
  );
}

export default Navbar;
