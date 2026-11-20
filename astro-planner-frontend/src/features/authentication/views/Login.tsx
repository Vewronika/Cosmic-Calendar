import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import type { LoginRequest } from '@/types/auth';
import { APP_CONFIG } from '@/services/config';
import styles from './Auth.module.css';
import { authService } from '../services/authService';

function Login() {
  const { login } = useAuth();
  const navigate = useNavigate();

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
      navigate(APP_CONFIG.ROUTES.HOME);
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
    <div className={styles.cardContainer}>
      <h2 className={styles.title}>Sign In to AstroPlanner</h2>

      {error && <p className={styles.errorMessage} role="alert">{error}</p>}

      <form onSubmit={handleSubmit}>
        <div className={styles.inputGroup}>
          <label htmlFor="login-email">Email Address:</label>
          <input
            id="login-email"
            name="email"
            className={styles.inputField}
            type="email"
            autoComplete="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
        </div>

        <div className={styles.inputGroup}>
          <label htmlFor="login-password">Password:</label>
          <input
            id="login-password"
            name="password"
            className={styles.inputField}
            type="password"
            autoComplete="current-password"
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
          {isSubmitting ? 'Signing in...' : 'Log In'}
        </button>
      </form>

      <p className={styles.authSwitchText}>
        Don't have an account?{' '}
        <Link to={APP_CONFIG.ROUTES.REGISTER}>Sign up here</Link>
      </p>
    </div>
  );
}

export default Login;
