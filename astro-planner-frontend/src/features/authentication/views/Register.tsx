import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { APP_CONFIG } from '@/services/config';
import styles from './Auth.module.css';
import { authService } from '../services/authService';

function Register() {
      const navigate = useNavigate();

      const [name, setName] = useState('');
      const [email, setEmail] = useState('');
      const [password, setPassword] = useState('');
      const [error, setError] = useState<string | null>(null);

      const [isLoading, setIsLoading] = useState(false);

      const handleSubmit = async (e: React.SyntheticEvent) => {
        e.preventDefault();
        setError(null);

      if (name.trim().length < 2) {
          setError('Please enter your full name.');
          return;
        }

      if (!email.includes('@')) {
          setError('Please enter a structurally valid email address.');
          return; 
        }

      if (password.length < 8) {
        setError('Password must contain at least 8 characters.');
        return; 
      }

        console.log("Submitting registration for:", {name, email, password});

        try{
            setIsLoading(true);

            const registerData = {
            name,
            email,
            password,
            autoLocation: true,
            latitude: null,
            longitude: null
            };

            await authService.register(registerData);

            navigate(APP_CONFIG.ROUTES.LOGIN);
        }
        catch (err: any){
            setError(err.message);
        }
        finally {
          setIsLoading(false);
        }
      }


    return (
        <div className={styles.cardContainer}>
            <h2 className={styles.title}>Create an Account</h2>

            {error && <p style={{color: 'red' }}>{error}</p>}

            <form onSubmit={handleSubmit}>
                <div className={styles.inputGroup}>
                    <label>Name:</label>
                    <input
                        className={styles.inputField}
                        type="text"
                        value={name}
                        onChange={(e) => setName(e.target.value)}
                        disabled={isLoading}
                        required
                    />
                </div>
                <div className={styles.inputGroup}>
                    <label>Email:</label>
                    <input
                        className={styles.inputField}
                        type="email"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        disabled={isLoading}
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
                        disabled={isLoading}
                        required
                    />
                </div>
                <button 
                    className={styles.submitButton} 
                    type="submit"
                    disabled={isLoading}
                    >
                        {isLoading ? 'Creating Account...' : 'Register'}
                    </button>
            </form>

            <p style={{ marginTop: '1rem', textAlign: 'center' }}>
              Already have an account? <Link to={APP_CONFIG.ROUTES.LOGIN} style={{ color: '#e5a3ed' }}>Sign in here</Link>
            </p>
            
        </div>
    );
}

export default Register;