import { useState, type FormEvent } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import type { LoginRequest } from '@/types/auth';
import { APP_CONFIG } from '@/services/config';
import styles from './Auth.module.css';
import { authService } from '../services/authService';

interface LoginLocationState {
  from?: {
    pathname?: unknown;
    search?: unknown;
    hash?: unknown;
  };
}

function Login() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const returnLocation = (location.state as LoginLocationState | null)?.from;
  const returnPath = returnLocation?.pathname;
  const hasSafeReturnPath =
    returnLocation !== undefined &&
    typeof returnPath === 'string' &&
    returnPath.startsWith('/') &&
    !returnPath.startsWith('//');
  const destination =
    hasSafeReturnPath
      ? {
          pathname: returnPath,
          search: typeof returnLocation.search === 'string' ? returnLocation.search : '',
          hash: typeof returnLocation.hash === 'string' ? returnLocation.hash : '',
        }
      : APP_CONFIG.ROUTES.HOME;

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (isSubmitting) return;

    setError(null);
    setIsSubmitting(true);

    const loginData: LoginRequest = { email, password };

    try {
      const data = await authService.login(loginData);
      login(data.user, data.accessToken);
      navigate(destination, { replace: true });
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : 'Login failed. Please try again.'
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
            <span className={styles.visualEyebrow}>A WINDOW TO THE NIGHT SKY</span>
            <h1>Find your place<br />under the <em>stars.</em></h1>
            <p>Keep the remarkable moments in the sky a little closer.</p>
          </div>
        </aside>

        <div className={styles.formPanel}>
          <div className={styles.formHeading}>
            <span className={styles.formEyebrow}>WELCOME BACK</span>
            <h2>Sign in</h2>
            <p>Pick up where your curiosity left off.</p>
          </div>

          {error && <p className={styles.errorMessage} role="alert">{error}</p>}

          <form onSubmit={handleSubmit} aria-busy={isSubmitting}>
            <div className={styles.inputGroup}>
              <label htmlFor="login-email">Email address</label>
              <input
                id="login-email"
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
              <label htmlFor="login-password">Password</label>
              <input
                id="login-password"
                name="password"
                className={styles.inputField}
                type="password"
                autoComplete="current-password"
                placeholder="Enter your password"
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
              <span>{isSubmitting ? 'Signing in...' : 'Sign in to AstroPlanner'}</span>
              <span aria-hidden="true">→</span>
            </button>
          </form>

          <p className={styles.authSwitchText}>
            New to AstroPlanner?{' '}
            <Link to={APP_CONFIG.ROUTES.REGISTER}>Create an account</Link>
          </p>
        </div>
      </section>
    </div>
  );
}

export default Login;
