import { useRef, useState, type KeyboardEvent } from 'react';
import { Link, NavLink } from 'react-router-dom';
import { useAuth } from '@/features/authentication/context/AuthContext';
import { APP_CONFIG } from '@/services/config';
import styles from './Navbar.module.css';

function NavigationBar() {
  const { user, logout } = useAuth();
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const menuButtonRef = useRef<HTMLButtonElement>(null);

  const closeMenu = () => setIsMenuOpen(false);
  const toggleMenu = () => setIsMenuOpen((isOpen) => !isOpen);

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

  const getLinkClassName = ({ isActive }: { isActive: boolean }) =>
    `${styles.navLink}${isActive ? ` ${styles.activeNavLink}` : ''}`;

  return (
    <nav className={styles.navbarContainer} aria-label="Main navigation">
      <div className={styles.navInner}>
        <Link to={APP_CONFIG.ROUTES.HOME} className={styles.brandLogo} onClick={closeMenu}>
          <span className={styles.brandMark} aria-hidden="true">✦</span>
          <span className={styles.brandName}>Astro<span>Planner</span></span>
        </Link>

        <div className={styles.primaryLinks}>
          <NavLink to={APP_CONFIG.ROUTES.HOME} end className={getLinkClassName}>
            Events
          </NavLink>
          <NavLink to={APP_CONFIG.ROUTES.STARS} className={getLinkClassName}>
            Star catalog
          </NavLink>
        </div>

        <div className={styles.menuWrapper}>
          <button
            ref={menuButtonRef}
            type="button"
            className={styles.menuTriggerBtn}
            onClick={toggleMenu}
            aria-expanded={isMenuOpen}
            aria-controls="astroplanner-navigation-menu"
            aria-label={isMenuOpen ? 'Close account menu' : 'Open account menu'}
          >
            <span className={styles.accountAvatar} aria-hidden="true">
              {user ? user.name.slice(0, 1).toUpperCase() : '✧'}
            </span>
            <span className={styles.accountLabel}>{user ? user.name : 'Account'}</span>
            <span className={`${styles.chevron}${isMenuOpen ? ` ${styles.chevronOpen}` : ''}`} aria-hidden="true" />
          </button>

          {isMenuOpen && (
            <div
              id="astroplanner-navigation-menu"
              className={styles.dropdownMenuCard}
              onKeyDown={handleMenuKeyDown}
            >
              <div className={styles.mobileMenuLinks}>
                <NavLink to={APP_CONFIG.ROUTES.HOME} end onClick={closeMenu}>Events</NavLink>
                <NavLink to={APP_CONFIG.ROUTES.STARS} onClick={closeMenu}>Star catalog</NavLink>
              </div>

              {user ? (
                <>
                  <div className={styles.menuEyebrow}>YOUR ACCOUNT</div>
                  <Link to={APP_CONFIG.ROUTES.PROFILE} onClick={closeMenu}>My profile</Link>
                  <button type="button" onClick={logoutClick} className={styles.dropdownLogoutBtn}>
                    Sign out
                  </button>
                </>
              ) : (
                <>
                  <div className={styles.menuEyebrow}>WELCOME</div>
                  <Link to={APP_CONFIG.ROUTES.LOGIN} onClick={closeMenu}>Sign in</Link>
                  <Link to={APP_CONFIG.ROUTES.REGISTER} onClick={closeMenu}>Create an account</Link>
                </>
              )}
            </div>
          )}
        </div>
      </div>
    </nav>
  );
}

export default NavigationBar;
