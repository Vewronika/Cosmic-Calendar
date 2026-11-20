import { useAuth } from '@/features/authentication/context/AuthContext';
import styles from './Profile.module.css';

function Profile() {
  const { user } = useAuth();
  const initials = user?.name.trim().charAt(0).toUpperCase() || 'A';

  return (
    <div className={styles.profilePage}>
      <header className={styles.pageIntro}>
        <span className={styles.eyebrow}>YOUR SPACE</span>
        <h1>Your profile.</h1>
        <p>Your AstroPlanner account and personal observing preferences.</p>
      </header>

      <section className={styles.profileCard} aria-labelledby="profile-name">
        <div className={styles.avatar} aria-hidden="true">{initials}</div>
        <div className={styles.profileIdentity}>
          <span className={styles.cardEyebrow}>SIGNED IN AS</span>
          <h2 id="profile-name">{user?.name || 'AstroPlanner user'}</h2>
          <p>{user?.email}</p>
        </div>
        <span className={styles.accountBadge}>ACCOUNT</span>
      </section>

      <section className={styles.comingSoonCard}>
        <span className={styles.comingSoonIcon} aria-hidden="true">✧</span>
        <div>
          <h2>More personal settings are on the horizon.</h2>
          <p>Profile editing and observing preferences are not available yet.</p>
        </div>
      </section>
    </div>
  );
}

export default Profile;
