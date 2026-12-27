import { createContext, useContext, useState, useEffect } from 'react';
import type { User } from '@/types/user';
import { authService } from '../services/authService';

interface AuthContextType {
  user: User | null;
  login: (user: User, accessToken: string) => void;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    try {
      const savedToken = localStorage.getItem('token');
      const savedUser = localStorage.getItem('user');

      // A session needs both values. Clear a partial session rather than
      // leaving mismatched data in localStorage.
      if (!savedToken || !savedUser) {
        localStorage.removeItem('token');
        localStorage.removeItem('user');
        return;
      }

      const parsedUser: unknown = JSON.parse(savedUser);

      if (!isStoredUser(parsedUser)) {
        throw new Error('Stored user data has an unexpected shape.');
      }

      setUser(parsedUser);
    } catch {
      // If storage cannot be read or the saved JSON is invalid, start logged out.
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      setUser(null);
    } finally {
      // The application must leave its initial loading state in every case.
      setLoading(false);
    }
  }, []);

  const login = (userData: User, accessToken: string) => {
    localStorage.setItem('token', accessToken);
    localStorage.setItem('user', JSON.stringify(userData));
    setUser(userData);
  };

  const clearSession = () => {
    setUser(null);
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  };

  const logout = () => {
    void authService.logout().catch(() => undefined);
    clearSession();
  };

  useEffect(() => {
    window.addEventListener('session-expired', clearSession);
    return () => window.removeEventListener('session-expired', clearSession);
  }, []);

  if (loading) {
    return <p>Loading application...</p>;
  }

  return (
    <AuthContext.Provider value={{ user, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

function isStoredUser(value: unknown): value is User {
  if (typeof value !== 'object' || value === null) {
    return false;
  }

  const candidate = value as Record<string, unknown>;

  return (
    typeof candidate.userId === 'number' &&
    typeof candidate.name === 'string' &&
    typeof candidate.email === 'string' &&
    typeof candidate.autoLocation === 'boolean' &&
    Array.isArray(candidate.locations) &&
    Array.isArray(candidate.subscriptions)
  );
}

export function useAuth() {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }

  return context;
}
