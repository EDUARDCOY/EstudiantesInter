export interface LoginRequest {
  userName: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  expiresAtUtc: string;
  userName: string;
  nombreCompleto: string;
  rol: string;
  estudianteId?: number | null;
}

export interface AuthSession extends LoginResponse {}
