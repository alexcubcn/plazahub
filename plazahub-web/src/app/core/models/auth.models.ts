export type AppRole = 'SUPER_ADMIN' | 'ADMIN' | 'GESTOR' | 'VIGILANTE' | 'PROPIETARIO' | 'INQUILINO';

export interface AuthUser {
  id: string;
  fullName: string;
  email: string;
  role: AppRole;
  parkingId: string | null;
}

export interface LoginResponse {
  accessToken: string;
  expiresIn: number;
  user: AuthUser;
}

export interface RefreshResponse {
  accessToken: string;
  expiresIn: number;
}

export interface InvitationDetails {
  emailDestino: string;
  rolDestino: string;
  invitadoPorName: string;
  expiresAt: string;
}
