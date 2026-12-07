import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';
import { ServicioSesion } from '../servicios/servicio-sesion';

export const guardiaSesion: CanActivateFn = (_ruta, estado) => {
  const servicioSesion = inject(ServicioSesion);
  const enrutador = inject(Router);

  return servicioSesion.cargarSesion().pipe(
    map((usuario) =>
      usuario
        ? true
        : enrutador.createUrlTree(['/iniciar-sesion'], {
            queryParams: { retorno: estado.url },
          }),
    ),
  );
};
