import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '@/features/authentication/context/AuthContext'; 
import { APP_CONFIG } from '@/services/config';
import styles from './Navbar.module.css';

function Navbar() {
  const { user, logout } = useAuth();
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const toggleMenu = () => setIsMenuOpen(!isMenuOpen);
  const logoutClick = () => { toggleMenu(); logout(); };

  return (
    <nav className={styles.navbarContainer}>
      <Link to={APP_CONFIG.ROUTES.HOME} className={styles.brandLogo} onClick={toggleMenu}>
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
            <Link to={APP_CONFIG.ROUTES.HOME} onClick={toggleMenu}>Feed</Link>
            <Link to={APP_CONFIG.ROUTES.STARS} onClick={toggleMenu}>Star Catalog</Link>
            
            {user ? (
              <>
                <Link to={APP_CONFIG.ROUTES.PROFILE} onClick={toggleMenu}>My Profile</Link>
                <hr className={styles.menuDivider} />
                <button 
                  onClick={logoutClick} 
                  className={styles.dropdownLogoutBtn}
                >
                  Log Out
                </button>
              </>
            ) : (
              <>
                <hr className={styles.menuDivider} />
                <Link to={APP_CONFIG.ROUTES.LOGIN} onClick={toggleMenu}>Sign In</Link>
                <Link to={APP_CONFIG.ROUTES.REGISTER} onClick={toggleMenu}>Create Account</Link>
              </>
            )}
          </div>
        )}
      </div>
    </nav>
  );
}

export default Navbar;
