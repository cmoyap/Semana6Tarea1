import { Routes } from '@angular/router';
import { guardiaInvitado } from './nucleo/guardias/guardia-invitado';
import { guardiaSesion } from './nucleo/guardias/guardia-sesion';

export const routes: Routes = [
  {
    path: 'iniciar-sesion',
    canActivate: [guardiaInvitado],
    loadComponent: () =>
      import('./paginas/inicio-sesion/inicio-sesion').then((modulo) => modulo.InicioSesion),
  },
  {
    path: 'productos',
    canActivate: [guardiaSesion],
    loadComponent: () =>
      import('./paginas/productos/productos').then((modulo) => modulo.Productos),
  },
  { path: '', pathMatch: 'full', redirectTo: 'productos' },
  { path: '**', redirectTo: 'productos' },
];
