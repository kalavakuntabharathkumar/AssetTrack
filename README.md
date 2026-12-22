# AssetTrack

An IT asset allocation starter application with an ASP.NET Core 8 minimal API, Angular 18 client and MySQL database.

## Start the API
- Install .NET 8 SDK and MySQL 8.
- Create a database named `assettrack`.
- Set `ConnectionStrings:Assets` (or `ConnectionStrings__Assets`) to a MySQL connection string.
- From `server/AssetTrack.Api`, run `dotnet restore` then `dotnet run --urls http://localhost:5000`.

The API uses EF Core. For a first local run, create the schema with `dotnet ef migrations add InitialCreate` and `dotnet ef database update` after installing the EF CLI.

## Start the Angular client
- Install Node.js 20 or newer.
- From `client`, run `npm install` and `npm start`.
- Open `http://localhost:4200`.

The API includes employee and asset CRUD, paginated asset and assignment lists, asset assignment, and asset return endpoints. The client includes asset entry, assignment controls, responsive layout and inventory pagination.

## Endpoints
`/api/employees`, `/api/employees/{id}`, `/api/assets`, `/api/assets/{id}`, `/api/assignments`, `/api/assignments/{id}/return`.
