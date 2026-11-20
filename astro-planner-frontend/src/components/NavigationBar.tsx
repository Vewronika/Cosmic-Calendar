import { useRef, useState, type KeyboardEvent } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '@/features/authentication/context/AuthContext';
import { APP_CONFIG } from '@/services/config';
import styles from './Navbar.module.css';

function Navbar() {
  const { user, logout } = useAuth();
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const menuButtonRef = useRef<HTMLButtonElement>(null);

  const toggleMenu = () => setIsMenuOpen((isOpen) => !isOpen);
  const closeMenu = () => setIsMenuOpen(false);

  const logoutClick = () => {
    closeMenu();
    logout();
  };

  const handleMenuKeyDown = (event: KeyboardEvent<HTMLDivElement>) => {
    if (event.key === 'Escape') {
      closeMenu();
      menuButtonRef.current?.focus();
    }
  };

  return (
    <nav className={styles.navbarContainer} aria-label="Main navigation">
      <Link to={APP_CONFIG.ROUTES.HOME} className={styles.brandLogo} onClick={closeMenu}>
        AstroPlanner
      </Link>

      <div className={styles.menuWrapper}>
        <button
          ref={menuButtonRef}
          type="button"
          className={styles.menuTriggerBtn}
          onClick={toggleMenu}
          aria-expanded={isMenuOpen}
          aria-controls="astroplanner-navigation-menu"
          aria-label={isMenuOpen ? 'Close navigation menu' : 'Open navigation menu'}
        >
          <span className={styles.triggerContent}>
            {user ? user.name : 'Menu'}
            <span className={styles.hamburgerIcon} aria-hidden="true" />
          </span>
        </button>

        {isMenuOpen && (
          <div
            id="astroplanner-navigation-menu"
            className={styles.dropdownMenuCard}
            onKeyDown={handleMenuKeyDown}
          >
            <Link to={APP_CONFIG.ROUTES.HOME} onClick={closeMenu}>Feed</Link>
            <Link to={APP_CONFIG.ROUTES.STARS} onClick={closeMenu}>Star Catalog</Link>

            {user ? (
              <>
                <Link to={APP_CONFIG.ROUTES.PROFILE} onClick={closeMenu}>My Profile</Link>
                <hr className={styles.menuDivider} />
                <button
                  type="button"
                  onClick={logoutClick}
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
