import type { UserDto } from './user';

export interface LoginRequestDto {
  email: string;
  password: string;
}

export interface RegisterUserRequestDto {
  name: string;
  email: string;
  password: string;
  autoLocation: boolean;
  latitude: number | null;
  longitude: number | null;
}

export interface LoginResponseDto {
  user: UserDto;
  accessToken: string;
}
