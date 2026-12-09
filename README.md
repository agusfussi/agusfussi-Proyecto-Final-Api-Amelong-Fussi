# ApiRestaurantes

Backend del menú QR (.NET 10, EF Core + SQLite, JWT, Swagger).

## Cómo levantarlo después de clonar o hacer pull

Correr todo en la carpeta donde está `ApiRestaurantes.csproj` (la raíz del repo):

```bash
dotnet tool restore
dotnet restore
dotnet tool run dotnet-ef database update
dotnet run
```

- `dotnet tool restore` instala la versión de `dotnet-ef` que usa el proyecto (10.0.12, fijada en `dotnet-tools.json`).
- `dotnet restore` genera `obj/project.assets.json`. Sin esto, `dotnet ef` falla con el error `NETSDK1004: Assets file ... not found`.
- `database update` crea `restaurantes.db` con las migraciones. El `.db` no se sube a git: cada uno tiene el suyo.

Swagger queda en `/swagger`.

## Si alguien agrega una migración

```bash
dotnet tool run dotnet-ef migrations add NombreDeLaMigracion
dotnet tool run dotnet-ef database update
```

Después del pull, el otro solo corre `dotnet tool run dotnet-ef database update`.
