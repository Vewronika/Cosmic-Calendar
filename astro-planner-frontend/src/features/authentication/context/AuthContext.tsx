import { createContext, useContext, useState, useEffect } from 'react';
import type { User } from '@/types/user';

interface AuthContextType {
  user: User | null;
  token: string | null;
  login: (user: User, token: string) => void;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {

  const [user, setUser] = useState<User | null>(null);
  const [token, setToken] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

useEffect(() => {
  try {
    const savedToken = localStorage.getItem('token');
    const savedUser = localStorage.getItem('user');

    if (!savedToken || !savedUser) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      return;
    }

    const parsedUser: User = JSON.parse(savedUser);

    setToken(savedToken);
    setUser(parsedUser);
  } catch {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    setToken(null);
    setUser(null);
  } finally {
    setLoading(false);
  }
}, []);


  const login = (userData: User, accessToken: string) => {
    setUser(userData);
    setToken(accessToken);
    
    localStorage.setItem('token', accessToken);
    localStorage.setItem('user', JSON.stringify(userData)); 
  };

  const logout = () => {
    setUser(null);
    setToken(null);

    localStorage.removeItem('token');
    localStorage.removeItem('user');
  };

  if (loading) {
    return <p>Loading application...</p>; 
  }

  return (
    <AuthContext.Provider value={{ user, token, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) throw new Error('useAuth must be used within an AuthProvider');
  return context;
}
