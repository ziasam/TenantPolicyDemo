# Tenant Policy API

## Overview

This is a small ASP.NET Core Web API that demonstrates how to keep data separated between different tenants.

Each tenant has its own customers and insurance policies. A tenant should never be able to access another tenant's data.

The project uses:

* ASP.NET Core Web API
* Entity Framework Core
* SQLite
* xUnit for testing

## Running Locally

Make sure you have the .NET SDK installed.

Run the following commands from the project folder:

```bash
dotnet restore
dotnet ef database update
dotnet run
```

The application uses SQLite, so you don't need to install or configure a separate database server.

## Testing the APIs

The APIs can be tested using **Postman** or **HTTPie**.

Each request must include the `X-Tenant-Id` header.

For example, using HTTPie:

```bash
http GET https://localhost:5001/api/customers/1/policy X-Tenant-Id:1
```

You can also use Postman by adding the following header:

```text
Key: X-Tenant-Id
Value: 1
```

Swagger is also available during development, but Postman or HTTPie can be used to test the APIs more easily with different tenant IDs.

## Tenant Isolation

Each API request needs to include the tenant ID using the `X-Tenant-Id` header.

For example:

```http
X-Tenant-Id: 1
```

The application gets the tenant ID from the current request and uses it as the tenant context.

EF Core global query filters are used to make sure that customers and policies are only returned for the current tenant.

For example, if Tenant 1 tries to request a customer that belongs to Tenant 2, the API will return `404 Not Found` instead of returning Tenant 2's data.

The controllers do not take the tenant ID from the URL or query parameters. This helps prevent a user from simply changing a tenant ID in the URL to access another tenant's data.

## Production Considerations

For this demo, the tenant ID is passed through the `X-Tenant-Id` header.

In a real production application, I would get the tenant ID from a validated authentication token or JWT claim instead of trusting a value directly from the request header.

For a larger application, I would also consider:

* SQL Server or PostgreSQL instead of SQLite
* Proper database indexes
* Connection pooling
* Centralized authentication and authorization
* Audit logging
* Rate limiting
* More integration and security tests

If the application becomes very large, we could also consider using separate databases or schemas for different tenants, depending on the required level of isolation, security, and scale.

## Tests

The test project covers the main tenant isolation requirements:

* A tenant can access its own customer's policy.
* A tenant cannot access another tenant's policy.
* Expiring policies are returned only for the requesting tenant.
