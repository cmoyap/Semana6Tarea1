import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, retry, throwError, timer } from 'rxjs';
import { ServicioCsrf } from '../servicios/servicio-csrf';
import { ServicioSesion } from '../servicios/servicio-sesion';

const METODOS_CON_CSRF = ['POST', 'PUT', 'PATCH', 'DELETE'];
const METODOS_REINTENTABLES = ['GET', 'HEAD', 'OPTIONS'];

export const interceptorSesion: HttpInterceptorFn = (solicitud, siguiente) => {
  const servicioCsrf = inject(ServicioCsrf);
  const servicioSesion = inject(ServicioSesion);
  const enrutador = inject(Router);

  const metodo = solicitud.method.toUpperCase();
  const token = servicioCsrf.obtenerToken();

  let solicitudPreparada = solicitud.clone({ withCredentials: true });

  if (METODOS_CON_CSRF.includes(metodo) && token) {
    solicitudPreparada = solicitudPreparada.clone({
      setHeaders: { 'X-XSRF-TOKEN': token },
    });
  }

  const respuesta = siguiente(solicitudPreparada);

  const respuestaConReintento = METODOS_REINTENTABLES.includes(metodo)
    ? respuesta.pipe(
        retry({
          count: 1,
          delay: (error: HttpErrorResponse) => {
            if (error.status === 0 || error.status >= 500) {
              return timer(400);
            }

            return throwError(() => error);
          },
        }),
      )
    : respuesta;

  return respuestaConReintento.pipe(
    catchError((error: HttpErrorResponse) => {
      const esRutaAutenticacion = solicitud.url.includes('/api/autenticacion/');

      if (error.status === 401 && !esRutaAutenticacion) {
        servicioSesion.limpiarSesionLocal();
        const urlActual = enrutador.url;
        const parametros =
          urlActual && urlActual !== '/iniciar-sesion' ? { retorno: urlActual } : {};

        void enrutador.navigate(['/iniciar-sesion'], { queryParams: parametros });
      }

      return throwError(() => error);
    }),
  );
};
