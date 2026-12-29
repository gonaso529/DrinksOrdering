import { Injectable, inject, signal } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment';

export interface Session { token: string; expiresAtUtc: string; establishmentId: number; fullName: string; role: string; }
const KEY = 'drinksordering.admin';

@Injectable({ providedIn: 'root' })
export class AdminApi {
  private http = inject(HttpClient);
  private base = environment.apiUrl;
  session = signal<Session | null>(this.restore());

  private restore(): Session | null {
    const s = JSON.parse(sessionStorage.getItem(KEY) ?? 'null') as Session | null;
    return s && Date.parse(s.expiresAtUtc) > Date.now() ? s : null;
  }

  async call<T = any>(method: string, path: string, body?: unknown): Promise<T> {
    const token = this.session()?.token;
    const headers = new HttpHeaders(token ? { Authorization: `Bearer ${token}` } : {});
    try {
      const res = await firstValueFrom(this.http.request<any>(method, `${this.base}/${path}`, { body, headers }));
      return res.data as T;
    } catch (e: any) {
      if (e.status === 401 && token) this.logout();
      throw new Error(e.error?.message ?? 'No se pudo completar la operación. Revisá que la API esté en marcha.');
    }
  }

  async login(establishmentId: number, username: string, password: string) {
    const s = await this.call<Session>('POST', 'auth/Login', { establishmentId, username, password });
    sessionStorage.setItem(KEY, JSON.stringify(s));
    this.session.set(s);
  }

  logout() { sessionStorage.removeItem(KEY); this.session.set(null); }
}
