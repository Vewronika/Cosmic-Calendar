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
    <div className={styles.cardContainer}>
      <h2 className={styles.title}>Create an Account</h2>

      {error && <p className={styles.errorMessage} role="alert">{error}</p>}

      <form onSubmit={handleSubmit}>
        <div className={styles.inputGroup}>
          <label htmlFor="register-name">Name:</label>
          <input
            id="register-name"
            name="name"
            className={styles.inputField}
            type="text"
            autoComplete="name"
            value={name}
            onChange={(e) => setName(e.target.value)}
            required
          />
        </div>

        <div className={styles.inputGroup}>
          <label htmlFor="register-email">Email:</label>
          <input
            id="register-email"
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
          <label htmlFor="register-password">Password:</label>
          <input
            id="register-password"
            name="password"
            className={styles.inputField}
            type="password"
            autoComplete="new-password"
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
          {isSubmitting ? 'Creating account...' : 'Register'}
        </button>
      </form>

      <p className={styles.authSwitchText}>
        Already have an account?{' '}
        <Link to={APP_CONFIG.ROUTES.LOGIN}>Sign in</Link>
      </p>
    </div>
  );
}

export default Register;
