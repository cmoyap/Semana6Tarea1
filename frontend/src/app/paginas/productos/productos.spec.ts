import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Productos } from './productos';

describe('Productos', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Productos],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('debe mostrar los productos en la tabla', () => {
    const fixture = TestBed.createComponent(Productos);
    fixture.detectChanges();

    const solicitud = http.expectOne('/api/productos');
    expect(solicitud.request.method).toBe('GET');

    solicitud.flush([
      {
        id: 1,
        codigo: 'P-001',
        nombre: 'Cemento',
        descripcion: 'Saco de 50 kg',
        precio: 12.5,
        stock: 10,
        categoria: 'Materiales',
        activo: true,
        fechaCreacion: '2026-12-07T00:00:00Z',
        fechaActualizacion: null,
      },
    ]);

    fixture.detectChanges();

    const filas = fixture.nativeElement.querySelectorAll('tbody tr');
    expect(filas.length).toBe(1);
    expect(filas[0].textContent).toContain('Cemento');
  });

  it('debe validar el formulario de producto', () => {
    const fixture = TestBed.createComponent(Productos);
    fixture.detectChanges();
    http.expectOne('/api/productos').flush([]);

    const componente = fixture.componentInstance;

    expect(componente.formulario.invalid).toBe(true);

    componente.formulario.setValue({
      codigo: 'P-002',
      nombre: 'Arena',
      descripcion: '',
      precio: 5,
      stock: 3,
      categoria: 'Materiales',
      activo: true,
    });

    expect(componente.formulario.valid).toBe(true);
  });
});
