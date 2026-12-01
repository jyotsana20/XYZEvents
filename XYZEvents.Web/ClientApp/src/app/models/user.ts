export type UserRole = 'SuperAdmin' | 'EventOrganiser' | 'Participant';

export interface User {
  id: number;
  fullName: string;
  email: string;
  role: UserRole;
  status: string;
}

export interface LoginDto {
  email: string;
  password: string;
}

export interface RegisterDto {
  fullName: string;
  email: string;
  password: string;
}

export interface TokenResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
}

export interface UpdateProfileDto {
  fullName: string;
}

export interface SuperAdminCreateUserDto {
  fullName: string;
  email: string;
  password: string;
  role: UserRole;
}

export interface SuperAdminUpdateUserDto {
  fullName: string;
  role: UserRole;
  status: string;
}
