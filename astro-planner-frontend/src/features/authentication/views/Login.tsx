import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import type { LoginRequest } from '@/types/auth';
import { Link } from 'react-router-dom';
import { APP_CONFIG } from '@/services/config';
import styles from './Auth.module.css';
import { authService } from '../services/authService';

function Login() {
  const { login } = useAuth();
  const navigate = useNavigate();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);

  const handleSubmit = async (e: React.SyntheticEvent) => {
    e.preventDefault();
    setError(null);

    const loginData: LoginRequest = { email, password };

    try {
      const data = await authService.login(loginData);

      login(data.user, data.accessToken);

      navigate(APP_CONFIG.ROUTES.HOME);
      } 
      catch (err: any) {
        setError(err.message); 
      }
  };

  return (
    <div className={styles.cardContainer}>
      <h2 className={styles.title}>Sign In to AstroPlanner</h2>
      
      {error && <p style={{ color: 'red' }}>{error}</p>}

      <form onSubmit={handleSubmit}>
        <div className={styles.inputGroup}>
          <label>Email Address:</label>
          <input 
            className={styles.inputField}
            type="email" 
            value={email} 
            onChange={(e) => setEmail(e.target.value)}
            required 
          />
        </div>

        <div className={styles.inputGroup}>
          <label>Password:</label>
          <input 
            className={styles.inputField}
            type="password" 
            value={password} 
            onChange={(e) => setPassword(e.target.value)} 
            required 
          />
        </div>

        <button className={styles.submitButton} type="submit">Log In</button>
      </form>
      <p style={{ marginTop: '1rem', textAlign: 'center' }}>
        Don't have an account?<Link to={APP_CONFIG.ROUTES.REGISTER} style={{ color: '#e5a3ed' }}>Sign up here</Link>
      </p>
    </div>
  );
}

export default Login;
