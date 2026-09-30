import { Navigate } from 'react-router-dom';
import { useAuth } from '@/features/authentication/context/AuthContext';
import { APP_CONFIG } from '@/services/config';

interface ProtectedRouteProps {
  children: React.ReactNode;
}

function ProtectedRoute({ children }: ProtectedRouteProps) {
  const { user } = useAuth();

  if (!user) {
    return <Navigate to={APP_CONFIG.ROUTES.LOGIN} replace />;
  }

  return <>{children}</>;
}

export default ProtectedRoute;
