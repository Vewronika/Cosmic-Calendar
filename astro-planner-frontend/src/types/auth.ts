import type { User } from './user';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterUserRequest {
  name: string;
  email: string;
  password: string;
  autoLocation: boolean;
  latitude: number | null;
  longitude: number | null;
}

export interface LoginResponse {
  user: User;
  accessToken: string;
}
