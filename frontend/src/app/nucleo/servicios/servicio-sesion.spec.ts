import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ServicioSesion } from './servicio-sesion';

describe('ServicioSesion', () => {
  let servicio: ServicioSesion;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    servicio = TestBed.inject(ServicioSesion);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('debe guardar el nombre de usuario al iniciar sesión', () => {
    servicio.iniciarSesion({ nombreUsuario: 'admin', contrasena: 'Admin123!' }).subscribe();

    const solicitud = http.expectOne('/api/autenticacion/iniciar-sesion');
    solicitud.flush({
      id: 1,
      nombreUsuario: 'admin',
      nombreCompleto: 'Administrador',
      rol: 'Administrador',
      tokenCsrf: 'token',
    });

    expect(localStorage.getItem('nombreUsuario')).toBe('admin');
  });

  it('debe limpiar el nombre de usuario al cerrar sesión', () => {
    localStorage.setItem('nombreUsuario', 'admin');

    servicio.cerrarSesion().subscribe();

    const solicitud = http.expectOne('/api/autenticacion/cerrar-sesion');
    solicitud.flush(null, { status: 204, statusText: 'No Content' });

    expect(localStorage.getItem('nombreUsuario')).toBeNull();
  });
});