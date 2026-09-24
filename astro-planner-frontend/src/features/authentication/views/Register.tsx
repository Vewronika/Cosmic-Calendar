import { useState } from 'react';
import { useNavigate } from 'react-router-dom';


function Register() {
      const navigate = useNavigate();

      const [name, setName] = useState('');
      const [email, setEmail] = useState('');
      const [password, setPassword] = useState('');
      const [error, setError] = useState<string | null>(null);

      const handleSubmit = async (e: React.SyntheticEvent) => {
        e.preventDefault();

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

            const response = await fetch('http://localhost:5161/api/auth/register', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(registerData),
            });

            if (!response.ok) {
                const errorData = await response.json().catch(() => null);
                throw new Error(errorData?.detail || 'Registration failed. Please check your credentials.');
            }

            navigate('/login');
        }
        catch (err: any){
            setError(err.message);
        }
      }


    return (
        <div className="register-container">
            <h2>Create an Account</h2>

            {error && <p style={{color: 'red' }}>{error}</p>}

            <form onSubmit={handleSubmit}>
                <div>
                    <label>Name:</label>
                    <input
                        type="text"
                        value={name}
                        onChange={(e) => setName(e.target.value)}
                        required
                    />
                </div>
                <div>
                    <label>Email:</label>
                    <input
                        type="email"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        required
                    />
                </div>
                <div>
                    <label>Password:</label>
                    <input
                        type="password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        required
                    />
                </div>
                <button type="submit">Register</button>
            </form>
        </div>
    );
}

export default Register;