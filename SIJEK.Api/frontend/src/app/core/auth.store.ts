import { Injectable, computed, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AuthStore {
  private readonly tokenKey = 'sijek_token';
  private readonly _token = signal<string | null>(this.readToken());

  readonly token = this._token.asReadonly();
  readonly isLoggedIn = computed(() => !!this._token());

  setToken(token: string): void {
    this._token.set(token);
    localStorage.setItem(this.tokenKey, token);
  }

  clear(): void {
    this._token.set(null);
    localStorage.removeItem(this.tokenKey);
  }

  private readToken(): string | null {
    try {
      return localStorage.getItem(this.tokenKey);
    } catch {
      return null;
    }
  }
}
