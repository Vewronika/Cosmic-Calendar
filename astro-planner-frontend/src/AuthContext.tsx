import { createContext, useContext, useState } from 'react';

export interface LocationDto {
  // We can leave this empty or add properties later
}

export interface SubscriptionDto {
  // Placeholder for later
}

export interface UserDto {
  userId: number;
  name: string;
  email: string;
  autoLocation: boolean;
  locations: LocationDto[];
  subscriptions: SubscriptionDto[];
}


interface AuthContextType {
  user: UserDto | null;
  token: string | null;
  login: (user: UserDto, token: string) => void;
  logout: () => void;
}


const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {

  const [user, setUser] = useState<UserDto | null>(null);
  const [token, setToken] = useState<string | null>(null);

  const login = (userData: UserDto, accessToken: string) => {
    setUser(userData);
    setToken(accessToken);
    // (Optional: We will later save the token to localStorage so the user stays logged in if they refresh)
  };

  const logout = () => {
    setUser(null);
    setToken(null);
  };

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
