# Countries Data Integration

This project demonstrates REST API consumption, data deserialization, database operations with EF Core, and parallel data processing in C#.

## Features

- Fetches country data from REST Countries API
- Stores data in SQL Server database
- Provides endpoints for parallel data analysis
- Implements clean architecture with services and DTOs

## Prerequisites

- .NET 6 SDK
- SQL Server or LocalDB

## Setup

1. Clone the repository
2. Run `dotnet restore`
3. Update connection string in `appsettings.json` if needed
4. Run `dotnet ef database update`
5. Run `dotnet run`

## API Endpoints

- `GET /api/countries/fetch` - Fetch and save countries
- `GET /api/countries/regions` - Get country count by region
- `GET /api/countries/population/{minPopulation}` - Get countries with population above value

## Implementation Details

- Uses HttpClient for API calls
- Uses System.Text.Json for deserialization
- Uses EF Core for database operations
- Uses Parallel.ForEach for parallel processing