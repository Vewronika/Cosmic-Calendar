import { apiFetch } from '@/services/api';
import { APP_CONFIG } from '@/services/config';
import type { LoginRequest, LoginResponse, RegisterRequest } from '@/types/auth';


export const authService = {
  async login(credentials: LoginRequest): Promise<LoginResponse> {
    return apiFetch<LoginResponse>(APP_CONFIG.API.ENDPOINTS.AUTH.LOGIN, {
      method: 'POST',
      body: credentials,
    });
  },

  async register(profileData: RegisterRequest): Promise<void> {
    return apiFetch<void>(APP_CONFIG.API.ENDPOINTS.AUTH.REGISTER, {
      method: 'POST',
      body: profileData,
    });
  },

  async logout(): Promise<void> {
    return apiFetch<void>(APP_CONFIG.API.ENDPOINTS.AUTH.LOGOUT, {method: 'POST'});
  },

};
