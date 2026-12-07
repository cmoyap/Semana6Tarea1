# Frontend

Aplicación Angular del sistema de productos.

## Desarrollo

```powershell
npm install
npm start
```

La aplicación queda disponible en `http://localhost:4200`.

El servidor de desarrollo usa `proxy.conf.json` para enviar las solicitudes `/api` al backend .NET en `http://localhost:5080`, de modo que las cookies de sesión funcionan en el mismo origen.

## Compilación

```powershell
npm run build
```

## Pruebas

```powershell
npm test
```
