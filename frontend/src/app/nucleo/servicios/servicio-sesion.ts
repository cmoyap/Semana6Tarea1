import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, catchError, finalize, of, shareReplay, tap } from 'rxjs';
import { SolicitudInicioSesion, UsuarioSesion } from '../modelos/usuario-sesion';
import { ServicioCsrf } from './servicio-csrf';

const CLAVE_NOMBRE_USUARIO = 'nombreUsuario';

@Injectable({ providedIn: 'root' })
export class ServicioSesion {
  private readonly http = inject(HttpClient);
  private readonly servicioCsrf = inject(ServicioCsrf);
  private readonly usuarioActual = signal<UsuarioSesion | null>(null);
  private readonly nombreUsuarioGuardado = signal(this.leerNombreUsuario());
  private solicitudSesion: Observable<UsuarioSesion | null> | null = null;

  readonly usuario = this.usuarioActual.asReadonly();
  readonly nombreUsuarioLocal = this.nombreUsuarioGuardado.asReadonly();

  iniciarSesion(solicitud: SolicitudInicioSesion): Observable<UsuarioSesion> {
    return this.http.post<UsuarioSesion>('/api/autenticacion/iniciar-sesion', solicitud).pipe(
      tap((usuario) => {
        this.usuarioActual.set(usuario);
        this.servicioCsrf.establecerToken(usuario.tokenCsrf);
        this.guardarNombreUsuario(usuario.nombreUsuario);
      }),
    );
  }

  cargarSesion(): Observable<UsuarioSesion | null> {
    const usuario = this.usuarioActual();

    if (usuario) {
      return of(usuario);
    }

    if (this.solicitudSesion) {
      return this.solicitudSesion;
    }

    this.solicitudSesion = this.http.get<UsuarioSesion>('/api/autenticacion/sesion').pipe(
      tap((respuesta) => {
        this.usuarioActual.set(respuesta);
        this.servicioCsrf.establecerToken(respuesta.tokenCsrf);
        this.guardarNombreUsuario(respuesta.nombreUsuario);
      }),
      catchError(() => {
        this.limpiarSesionLocal();
        return of(null);
      }),
      finalize(() => {
        this.solicitudSesion = null;
      }),
      shareReplay(1),
    );

    return this.solicitudSesion;
  }

  cerrarSesion(): Observable<void> {
    return this.http
      .post<void>('/api/autenticacion/cerrar-sesion', {})
      .pipe(finalize(() => this.limpiarSesionLocal()));
  }

  limpiarSesionLocal(): void {
    this.usuarioActual.set(null);
    this.servicioCsrf.limpiar();
    localStorage.removeItem(CLAVE_NOMBRE_USUARIO);
    this.nombreUsuarioGuardado.set('');
  }

  private guardarNombreUsuario(nombreUsuario: string): void {
    localStorage.setItem(CLAVE_NOMBRE_USUARIO, nombreUsuario);
    this.nombreUsuarioGuardado.set(nombreUsuario);
  }

  private leerNombreUsuario(): string {
    return localStorage.getItem(CLAVE_NOMBRE_USUARIO) ?? '';
  }
}