import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { InicioSesion } from './inicio-sesion';

describe('InicioSesion', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InicioSesion],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();
  });

  it('debe validar el formulario de acceso', () => {
    const fixture = TestBed.createComponent(InicioSesion);
    const componente = fixture.componentInstance;

    expect(componente.formulario.invalid).toBe(true);

    componente.formulario.setValue({
      nombreUsuario: 'admin',
      contrasena: 'Admin123!',
    });

    expect(componente.formulario.valid).toBe(true);
  });
});
