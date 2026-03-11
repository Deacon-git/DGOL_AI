import client from './client'

export interface LoginRequest { username: string; password: string }
export interface RegisterRequest { username: string; email: string; password: string }
export interface AuthResponse {
  token: string; username: string; email: string; role: string; expiresAt: string
}

export const authApi = {
  login: (data: LoginRequest) =>
    client.post<AuthResponse>('/auth/login', data).then((r) => r.data),
  register: (data: RegisterRequest) =>
    client.post<AuthResponse>('/auth/register', data).then((r) => r.data),
}
