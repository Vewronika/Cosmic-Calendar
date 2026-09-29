import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '@/features/authentication/context/AuthContext'; 
import { APP_CONFIG } from '@/services/config';
import styles from './Navbar.module.css';

function Navbar() {
  const { user, logout } = useAuth();
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const toggleMenu = () => setIsMenuOpen(!isMenuOpen);
  const closeMenu = () => setIsMenuOpen(false);

  return (
    <nav className={styles.navbarContainer}>
      <Link to={APP_CONFIG.ROUTES.HOME} className={styles.brandLogo} onClick={closeMenu}>
        AstroPlanner
      </Link>

      <div className={styles.menuWrapper}>
        <button className={styles.menuTriggerBtn} onClick={toggleMenu}>
          <span className={styles.triggerContent}>
            {user ? user.name : 'Menu'}
            <span className={styles.hamburgerIcon}></span>
          </span>
        </button>

        {isMenuOpen && (
          <div className={styles.dropdownMenuCard}>
            <Link to={APP_CONFIG.ROUTES.HOME} onClick={closeMenu}>Feed</Link>
            <Link to={APP_CONFIG.ROUTES.STARS} onClick={closeMenu}>Star Catalog</Link>
            
            {user ? (
              <>
                <Link to={APP_CONFIG.ROUTES.PROFILE} onClick={closeMenu}>My Profile</Link>
                <hr className={styles.menuDivider} />
                <button 
                  onClick={() => { logout(); closeMenu(); }} 
                  className={styles.dropdownLogoutBtn}
                >
                  Log Out
                </button>
              </>
            ) : (
              <>
                <hr className={styles.menuDivider} />
                <Link to={APP_CONFIG.ROUTES.LOGIN} onClick={closeMenu}>Sign In</Link>
                <Link to={APP_CONFIG.ROUTES.REGISTER} onClick={closeMenu}>Create Account</Link>
              </>
            )}
          </div>
        )}
      </div>
    </nav>
  );
}

export default Navbar;
