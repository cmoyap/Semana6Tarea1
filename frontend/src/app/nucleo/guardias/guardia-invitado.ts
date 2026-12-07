import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';
import { ServicioSesion } from '../servicios/servicio-sesion';

export const guardiaInvitado: CanActivateFn = () => {
  const servicioSesion = inject(ServicioSesion);
  const enrutador = inject(Router);

  return servicioSesion
    .cargarSesion()
    .pipe(map((usuario) => (usuario ? enrutador.createUrlTree(['/productos']) : true)));
};
