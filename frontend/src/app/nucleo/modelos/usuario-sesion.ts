export interface UsuarioSesion {
  id: number;
  nombreUsuario: string;
  nombreCompleto: string;
  rol: string;
  tokenCsrf: string;
}

export interface SolicitudInicioSesion {
  nombreUsuario: string;
  contrasena: string;
}
