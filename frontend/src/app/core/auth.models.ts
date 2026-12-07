/** Matches the backend UserRole enum (serialized as a number). */
export enum UserRole {
  Customer = 1,
  Admin = 2,
  Agent = 3,
}

export const USER_ROLE_LABELS: Record<UserRole, string> = {
  [UserRole.Customer]: 'Customer',
  [UserRole.Admin]: 'Admin',
  [UserRole.Agent]: 'Agent',
};

export interface User {
  userId: number;
  name: string;
  email: string;
  role: UserRole;
  departmentId: number | null;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  name?: string;
  email: string;
  password: string;
}

export interface ForgotPasswordRequest {
  email: string;
}

export interface ResetPasswordRequest {
  email: string;
  token: string;
  newPassword: string;
}

export interface AuthResponse {
  accessToken: string;
  expiresAt: string;
  user: User;
}

export interface ForgotPasswordResponse {
  message: string;
  resetToken: string | null;
}

export interface MessageResponse {
  message: string;
}

/** What we keep in localStorage. */
export interface Session {
  accessToken: string;
  expiresAt: string;
  user: User;
}
