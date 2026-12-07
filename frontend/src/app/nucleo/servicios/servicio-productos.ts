import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Producto, SolicitudCrearProducto } from '../modelos/producto';

@Injectable({ providedIn: 'root' })
export class ServicioProductos {
  private readonly http = inject(HttpClient);

  listar(): Observable<Producto[]> {
    return this.http.get<Producto[]>('/api/productos');
  }

  crear(solicitud: SolicitudCrearProducto): Observable<Producto> {
    return this.http.post<Producto>('/api/productos', solicitud);
  }
}
