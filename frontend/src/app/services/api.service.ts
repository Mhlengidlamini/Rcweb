import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  confirmPassword: string;
}

export interface LoginRequest {
  email: string;
  password: string;
  rememberMe: boolean;
}

export interface UserDto {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
}

export interface MeResponse {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  roles: string[];
  portal: 'admin' | 'student';
}

export interface SessionEventDto {
  id: number;
  applicationUserId: string;
  subject: string;
  start: string;
  end?: string;
  description: string;
  isFullDay: boolean;
  themeColor: string;
}

export interface AiChatResponse {
  reply: string;
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly baseUrl = '/api';

  constructor(private readonly http: HttpClient) {}

  register(payload: RegisterRequest): Observable<{ message: string; errors?: string[] }> {
    return this.http.post<{ message: string; errors?: string[] }>(`${this.baseUrl}/auth/register`, payload, {
      withCredentials: true
    });
  }

  login(payload: LoginRequest): Observable<{ message: string; portal: 'admin' | 'student' }> {
    return this.http.post<{ message: string; portal: 'admin' | 'student' }>(`${this.baseUrl}/auth/login`, payload, {
      withCredentials: true
    });
  }

  me(): Observable<MeResponse> {
    return this.http.get<MeResponse>(`${this.baseUrl}/auth/me`, {
      withCredentials: true
    });
  }

  logout(): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.baseUrl}/auth/logout`, {}, { withCredentials: true });
  }

  users(): Observable<UserDto[]> {
    return this.http.get<UserDto[]>(`${this.baseUrl}/users`, { withCredentials: true });
  }

  tutorsByFaculty(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/tutors/by-faculty`, { withCredentials: true });
  }

  events(): Observable<SessionEventDto[]> {
    return this.http.get<SessionEventDto[]>(`${this.baseUrl}/events`, { withCredentials: true });
  }

  saveEvent(payload: Partial<SessionEventDto>): Observable<any> {
    return this.http.post(`${this.baseUrl}/events`, payload, { withCredentials: true });
  }

  deleteEvent(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/events/${id}`, { withCredentials: true });
  }

  profile(): Observable<{ fullName: string; email: string; phone: string }> {
    return this.http.get<{ fullName: string; email: string; phone: string }>(`${this.baseUrl}/profile`, { withCredentials: true });
  }

  updateProfile(payload: { fullName: string; email: string; phone: string }): Observable<any> {
    return this.http.put(`${this.baseUrl}/profile`, payload, { withCredentials: true });
  }

  adminUsers(): Observable<UserDto[]> {
    return this.http.get<UserDto[]>(`${this.baseUrl}/admin/users`, { withCredentials: true });
  }

  userRoles(userId: string): Observable<{ userId: string; userName: string; currentRole: string; allRoles: string[] }> {
    return this.http.get<{ userId: string; userName: string; currentRole: string; allRoles: string[] }>(`${this.baseUrl}/admin/users/${userId}/roles`, {
      withCredentials: true
    });
  }

  updateUserRole(userId: string, selectedRole: string): Observable<any> {
    return this.http.put(`${this.baseUrl}/admin/users/${userId}/roles`, { selectedRole }, { withCredentials: true });
  }

  aiChat(message: string): Observable<AiChatResponse> {
    return this.http.post<AiChatResponse>(`${this.baseUrl}/ai/chat`, { message }, { withCredentials: true });
  }
}
