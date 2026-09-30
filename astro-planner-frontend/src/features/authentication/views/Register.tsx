import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { APP_CONFIG } from '@/services/config';
import styles from './Auth.module.css';
import { authService } from '../services/authService';

function Register() {
      const navigate = useNavigate();

      const [name, setName] = useState('');
      const [email, setEmail] = useState('');
      const [password, setPassword] = useState('');
      const [error, setError] = useState<string | null>(null);

      const handleSubmit = async (e: React.SyntheticEvent) => {
        e.preventDefault();
        setError(null);

        console.log("Submitting registration for:", {name, email, password});

        try{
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
                <button className={styles.submitButton} type="submit">Register</button>
            </form>
        </div>
    );
}

export default Register;