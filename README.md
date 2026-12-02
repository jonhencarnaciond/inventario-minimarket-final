# Inventario Minimarket - Pruebas con Selenium

Aplicación web en ASP.NET Core (Razor Pages) con SQLite, login y CRUD de productos.

## Cómo ejecutar
1. Levantar la aplicación:
```
cd MinimarketWeb/MinimarketWeb
dotnet run --launch-profile http
```
2. En otra terminal, ejecutar las pruebas:
```
cd MinimarketWeb
dotnet test PracticaTests/PracticaTests.csproj
```
Requisitos: .NET 9 y Google Chrome. Usuario: `admin` / Contraseña: `Admin123`

## Pruebas
16 escenarios en 5 historias de usuario (camino feliz, negativas y límites).
El reporte HTML y las capturas se generan en `MinimarketWeb/PracticaTests/TestResults`.

## Historias de usuario
https://jonh-minimarket.atlassian.net/jira/software/projects/INV/summary
