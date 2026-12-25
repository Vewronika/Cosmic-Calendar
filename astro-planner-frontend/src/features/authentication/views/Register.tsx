import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { APP_CONFIG } from '@/services/config';
import styles from './Auth.module.css';
import { authService } from '../services/authService';
import type { RegisterRequest } from '@/types/auth';

function Register() {
  const navigate = useNavigate();

  const [name, setName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (isSubmitting) return;

    setError(null);
    setIsSubmitting(true);

    const registerData: RegisterRequest = {
      name,
      email,
      password,
      autoLocation: true,
      latitude: null,
      longitude: null,
    };

    try {
      await authService.register(registerData);
      navigate(APP_CONFIG.ROUTES.LOGIN);
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : 'Registration failed. Please try again.'
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className={styles.authPage}>
      <section className={styles.authCard}>
        <aside className={styles.authVisual}>
          <Link to={APP_CONFIG.ROUTES.HOME} className={styles.authBrand}>
            <span className={styles.brandMark} aria-hidden="true">✦</span>
            <span>Astro<span>Planner</span></span>
          </Link>

          <div className={styles.visualArt} aria-hidden="true">
            <span className={styles.artOrbitOne} />
            <span className={styles.artOrbitTwo} />
            <span className={styles.artPlanet} />
            <span className={styles.artStar}>✦</span>
            <span className={styles.artTinyStar}>·</span>
          </div>

          <div className={styles.visualCopy}>
            <span className={styles.visualEyebrow}>MAKE ROOM FOR WONDER</span>
            <h1>Your next<br />clear night <em>starts here.</em></h1>
            <p>Discover what's happening above you and never miss a reason to look up.</p>
          </div>
        </aside>

        <div className={styles.formPanel}>
          <div className={styles.formHeading}>
            <span className={styles.formEyebrow}>JOIN THE JOURNEY</span>
            <h2>Create your account</h2>
            <p>A few details, then you're ready to explore.</p>
          </div>

          {error && <p className={styles.errorMessage} role="alert">{error}</p>}

          <form onSubmit={handleSubmit} aria-busy={isSubmitting}>
            <div className={styles.inputGroup}>
              <label htmlFor="register-name">Your name</label>
              <input
                id="register-name"
                name="name"
                className={styles.inputField}
                type="text"
                autoComplete="name"
                placeholder="How should we call you?"
                value={name}
                onChange={(e) => setName(e.target.value)}
                required
              />
            </div>

            <div className={styles.inputGroup}>
              <label htmlFor="register-email">Email address</label>
              <input
                id="register-email"
                name="email"
                className={styles.inputField}
                type="email"
                autoComplete="email"
                placeholder="you@example.com"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                required
              />
            </div>

            <div className={styles.inputGroup}>
              <label htmlFor="register-password">Password</label>
              <input
                id="register-password"
                name="password"
                className={styles.inputField}
                type="password"
                autoComplete="new-password"
                placeholder="Create a password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
              />
            </div>

            <button
              className={styles.submitButton}
              type="submit"
              disabled={isSubmitting}
            >
              <span>{isSubmitting ? 'Creating account...' : 'Create account'}</span>
              <span aria-hidden="true">→</span>
            </button>
          </form>

          <p className={styles.authSwitchText}>
            Already have an account?{' '}
            <Link to={APP_CONFIG.ROUTES.LOGIN}>Sign in</Link>
          </p>
        </div>
      </section>
    </div>
  );
}

export default Register;
