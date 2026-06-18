export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  expiresAt: string;
  displayName: string;
  employeeId: string;
}

export interface AuthSession {
  accessToken: string;
  expiresAt: string;
  displayName: string;
  employeeId: string;
}
