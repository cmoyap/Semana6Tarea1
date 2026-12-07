import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, map, tap } from 'rxjs';

interface RespuestaTokenCsrf {
  token: string;
}

@Injectable({ providedIn: 'root' })
export class ServicioCsrf {
  private readonly http = inject(HttpClient);
  private readonly tokenActual = signal<string | null>(null);

  cargarToken(): Observable<string> {
    return this.http.get<RespuestaTokenCsrf>('/api/autenticacion/csrf').pipe(
      map((respuesta) => respuesta.token),
      tap((token) => this.tokenActual.set(token)),
    );
  }

  establecerToken(token: string): void {
    this.tokenActual.set(token);
  }

  obtenerToken(): string | null {
    return this.tokenActual();
  }

  limpiar(): void {
    this.tokenActual.set(null);
  }
}
