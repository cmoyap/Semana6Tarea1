import { CurrencyPipe, DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Producto } from '../../nucleo/modelos/producto';
import { ServicioProductos } from '../../nucleo/servicios/servicio-productos';
import { ServicioSesion } from '../../nucleo/servicios/servicio-sesion';

type CampoFormulario = 'codigo' | 'nombre' | 'descripcion' | 'precio' | 'stock' | 'categoria';

@Component({
  selector: 'app-productos',
  imports: [ReactiveFormsModule, CurrencyPipe, DatePipe],
  templateUrl: './productos.html',
  styleUrl: './productos.css',
})
export class Productos implements OnInit {
  private readonly servicioSesion = inject(ServicioSesion);
  private readonly servicioProductos = inject(ServicioProductos);
  private readonly enrutador = inject(Router);
  private readonly constructorFormulario = inject(FormBuilder);

  readonly usuario = this.servicioSesion.usuario;
  readonly esAdministrador = computed(() => this.usuario()?.rol === 'Administrador');

  readonly productos = signal<Producto[]>([]);
  readonly cargando = signal(false);
  readonly errorCarga = signal<string | null>(null);
  readonly mensajeExito = signal<string | null>(null);
  readonly mostrandoFormulario = signal(false);
  readonly guardando = signal(false);
  readonly errorGuardado = signal<string | null>(null);

  readonly formulario = this.constructorFormulario.nonNullable.group({
    codigo: ['', [Validators.required, Validators.maxLength(30)]],
    nombre: ['', [Validators.required, Validators.maxLength(100)]],
    descripcion: ['', [Validators.maxLength(500)]],
    precio: [0, [Validators.required, Validators.min(0.01)]],
    stock: [0, [Validators.required, Validators.min(0)]],
    categoria: ['', [Validators.required, Validators.maxLength(50)]],
    activo: [true],
  });

  ngOnInit(): void {
    this.cargarProductos();
  }

  cargarProductos(): void {
    this.cargando.set(true);
    this.errorCarga.set(null);

    this.servicioProductos.listar().subscribe({
      next: (productos) => {
        this.productos.set(productos);
        this.cargando.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.errorCarga.set(
          this.obtenerMensajeError(error, 'No se pudieron cargar los productos.'),
        );
        this.cargando.set(false);
      },
    });
  }

  abrirFormulario(): void {
    this.errorGuardado.set(null);
    this.mostrandoFormulario.set(true);
  }

  cerrarFormulario(): void {
    this.mostrandoFormulario.set(false);
    this.errorGuardado.set(null);
    this.restablecerFormulario();
  }

  guardarProducto(): void {
    if (this.formulario.invalid || this.guardando()) {
      this.formulario.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    this.errorGuardado.set(null);

    const valores = this.formulario.getRawValue();

    this.servicioProductos
      .crear({
        codigo: valores.codigo.trim(),
        nombre: valores.nombre.trim(),
        descripcion: valores.descripcion.trim(),
        precio: Number(valores.precio),
        stock: Number(valores.stock),
        categoria: valores.categoria.trim(),
        activo: valores.activo,
      })
      .subscribe({
        next: (producto) => {
          this.guardando.set(false);
          this.mostrandoFormulario.set(false);
          this.restablecerFormulario();
          this.mensajeExito.set(`Producto ${producto.codigo} creado correctamente.`);
          this.cargarProductos();
        },
        error: (error: HttpErrorResponse) => {
          this.guardando.set(false);
          this.errorGuardado.set(
            this.obtenerMensajeError(error, 'No se pudo guardar el producto.'),
          );
        },
      });
  }

  cerrarSesion(): void {
    this.servicioSesion.cerrarSesion().subscribe({
      next: () => void this.enrutador.navigate(['/iniciar-sesion']),
      error: () => void this.enrutador.navigate(['/iniciar-sesion']),
    });
  }

  mensajeError(campo: CampoFormulario): string | null {
    const control = this.formulario.controls[campo];

    if (!control.touched || control.valid) {
      return null;
    }

    if (control.hasError('required')) {
      return 'Este campo es obligatorio.';
    }

    const errorLongitud = control.getError('maxlength');
    if (errorLongitud) {
      return `Máximo ${errorLongitud.requiredLength} caracteres.`;
    }

    const errorMinimo = control.getError('min');
    if (errorMinimo) {
      return `El valor mínimo es ${errorMinimo.min}.`;
    }

    return 'Revisa este campo.';
  }

  private restablecerFormulario(): void {
    this.formulario.reset({
      codigo: '',
      nombre: '',
      descripcion: '',
      precio: 0,
      stock: 0,
      categoria: '',
      activo: true,
    });
  }

  private obtenerMensajeError(error: HttpErrorResponse, mensajePredeterminado: string): string {
    if (error.status === 401) {
      return 'La sesión expiró. Inicia sesión nuevamente.';
    }

    if (error.status === 403) {
      return 'No tienes permisos para realizar esta acción.';
    }

    if (error.status === 400) {
      return error.error?.detail ?? 'Revisa los datos enviados.';
    }

    if (error.status === 0) {
      return 'No se pudo conectar con el servidor.';
    }

    return mensajePredeterminado;
  }
}
