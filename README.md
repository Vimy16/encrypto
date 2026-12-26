# Encrypto

Encrypto is an ASP.NET Core API that accepts a string and returns its hashed or encrypted form.

The API is designed to support multiple hashing and encryption algorithms. A request selects the operation and algorithm, and the response contains the resulting string. Hashing is one-way; encryption can be reversed when the appropriate key and algorithm are supplied.

## Planned features

- Symmetric encryption
- Asymmetric encryption
- String hashing
- Key and configuration management
- Pluggable encryption and hashing providers

## Project structure

- `Api/` - API-level configuration and shared API components
- `Controllers/` - HTTP request and response endpoints
- `Business/` - application workflows and algorithm orchestration
- `Background/` - background jobs and scheduled operations
- `Data/` - data access, persistence, and repositories
- `Models/` - internal domain and entity models
- `DTOs/` - request and response data transfer objects

## Technology

- ASP.NET Core
- .NET 11
- OpenAPI
- BCrypt.Net-Next

## Bcrypt endpoints

Hash a value:

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:5237/api/bcrypt/hash -ContentType "application/json" -Body '{"value":"my-secret"}'
```

Verify a value against a hash:

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:5237/api/bcrypt/verify -ContentType "application/json" -Body '{"value":"my-secret","hash":"$2a$12$..."}'
```

## Running the API

```powershell
dotnet restore
dotnet run
```