import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly TOKEN_KEY = 'ss_token';
  isLoggedIn = signal(!!localStorage.getItem(this.TOKEN_KEY));

  constructor(private http: HttpClient, private router: Router) {}

  register(payload: { name: string; email: string; password: string }) {
    return this.http.post<{ token: string }>(`${environment.apiUrl}/auth/register`, payload)
      .pipe(tap(res => this.saveToken(res.token)));
  }

  login(payload: { email: string; password: string }) {
    return this.http.post<{ token: string }>(`${environment.apiUrl}/auth/login`, payload)
      .pipe(tap(res => this.saveToken(res.token)));
  }

  logout() {
    localStorage.removeItem(this.TOKEN_KEY);
    this.isLoggedIn.set(false);
    this.router.navigate(['/login']);
  }

  getToken() { return localStorage.getItem(this.TOKEN_KEY); }

  private saveToken(token: string) {
    localStorage.setItem(this.TOKEN_KEY, token);
    this.isLoggedIn.set(true);
  }
}