# ReservaCineApp

Aplicacion web desarrollada con ASP.NET Core MVC para administrar peliculas, funciones, salas, reservas, clientes y empleados.

## Stack

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Identity

## Funcionalidades

- ABM de peliculas, funciones, salas y personas
- Gestion de reservas
- Autenticacion de usuarios
- Persistencia con Entity Framework
- Migraciones incluidas en el repositorio

## Ejecutar en local

```bash
dotnet restore
dotnet run --project ReservaCine/ReservaCine.csproj
```

## Requisitos

- .NET 8 SDK
- Una cadena de conexion valida para `CineDB`

## Nota

El proyecto incluye migraciones y estructura MVC completa para mostrar organizacion de backend y servidor renderizado.
