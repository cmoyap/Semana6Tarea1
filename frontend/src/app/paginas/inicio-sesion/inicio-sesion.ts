import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { of, switchMap } from 'rxjs';
import { ServicioCsrf } from '../../nucleo/servicios/servicio-csrf';
import { ServicioSesion } from '../../nucleo/servicios/servicio-sesion';

@Component({
  selector: 'app-inicio-sesion',
  imports: [ReactiveFormsModule],
  templateUrl: './inicio-sesion.html',
  styleUrl: './inicio-sesion.css',
})
export class InicioSesion {
  private readonly constructorFormulario = inject(FormBuilder);
  private readonly servicioSesion = inject(ServicioSesion);
  private readonly servicioCsrf = inject(ServicioCsrf);
  private readonly enrutador = inject(Router);
  private readonly ruta = inject(ActivatedRoute);
  private readonly referenciaDestruccion = inject(DestroyRef);

  readonly enviando = signal(false);
  readonly errorServidor = signal<string | null>(null);

  readonly formulario = this.constructorFormulario.nonNullable.group({
    nombreUsuario: ['', [Validators.required, Validators.maxLength(50)]],
    contrasena: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(100)]],
  });

  iniciarSesion(): void {
    if (this.formulario.invalid || this.enviando()) {
      this.formulario.markAllAsTouched();
      return;
    }

    this.enviando.set(true);
    this.errorServidor.set(null);

    const token = this.servicioCsrf.obtenerToken();
    const token$ = token ? of(token) : this.servicioCsrf.cargarToken();

    token$
      .pipe(
        switchMap(() => this.servicioSesion.iniciarSesion(this.formulario.getRawValue())),
        takeUntilDestroyed(this.referenciaDestruccion),
      )
      .subscribe({
        next: () => {
          const retorno = this.ruta.snapshot.queryParamMap.get('retorno');
          const destino = retorno && retorno.startsWith('/') ? retorno : '/productos';
          void this.enrutador.navigateByUrl(destino);
        },
        error: (error: HttpErrorResponse) => {
          this.enviando.set(false);
          this.errorServidor.set(this.obtenerMensajeError(error));
        },
      });
  }

  mensajeNombreUsuario(): string | null {
    const control = this.formulario.controls.nombreUsuario;

    if (!control.touched || control.valid) {
      return null;
    }

    if (control.hasError('required')) {
      return 'El usuario es obligatorio.';
    }

    if (control.hasError('maxlength')) {
      return 'El usuario no puede superar los 50 caracteres.';
    }

    return 'Revisa el usuario.';
  }

  mensajeContrasena(): string | null {
    const control = this.formulario.controls.contrasena;

    if (!control.touched || control.valid) {
      return null;
    }

    if (control.hasError('required')) {
      return 'La contraseña es obligatoria.';
    }

    if (control.hasError('minlength')) {
      return 'La contraseña debe tener al menos 8 caracteres.';
    }

    if (control.hasError('maxlength')) {
      return 'La contraseña no puede superar los 100 caracteres.';
    }

    return 'Revisa la contraseña.';
  }

  private obtenerMensajeError(error: HttpErrorResponse): string {
    if (error.status === 401) {
      return 'Usuario o contraseña incorrectos.';
    }

    if (error.status === 429) {
      return 'Demasiados intentos. Espera un minuto y vuelve a probar.';
    }

    if (error.status === 400) {
      return error.error?.detail ?? 'Revisa los datos ingresados.';
    }

    if (error.status === 0) {
      return 'No se pudo conectar con el servidor.';
    }

    return 'Ocurrió un error inesperado. Intenta nuevamente.';
  }
}
