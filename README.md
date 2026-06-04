# Unit Conversion API

A RESTful ASP.NET Core Web API that converts numerical values between units of measurement across multiple categories (length, temperature, and weight).

---

## Table of Contents

- [Getting Started](#getting-started)
- [Running the Project](#running-the-project)
- [API Usage](#api-usage)
- [Supported Units](#supported-units)
- [Project Structure](#project-structure)
- [Design Decisions](#design-decisions)
- [Running Tests](#running-tests)

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8) or later

### Clone and build

```bash
git clone <repository-url>
cd UnitConversion
dotnet build
```

---

## Running the Project

```bash
dotnet run --project src/UnitConversion.API
```

Once running, open your browser and navigate to:

```
http://localhost:5000
```

This will open the **Swagger UI** where you can explore and test the API interactively.

> **Note:** The exact port is printed in the terminal on startup (e.g. `Now listening on: http://localhost:5000`).

---

## API Usage

### `POST /api/conversion/convert`

Converts a numerical value from one unit to another.

#### Request body

```json
{
  "value": 100,
  "fromUnit": "celsius",
  "toUnit": "fahrenheit"
}
```

| Field      | Type   | Required | Description                        |
|------------|--------|----------|------------------------------------|
| `value`    | number | Yes      | The numerical value to convert     |
| `fromUnit` | string | Yes      | The source unit (case-insensitive) |
| `toUnit`   | string | Yes      | The target unit (case-insensitive) |

#### Successful response — `200 OK`

```json
{
  "inputValue": 100,
  "fromUnit": "celsius",
  "toUnit": "fahrenheit",
  "result": 212.0
}
```

#### Error response — `400 Bad Request`

```json
{
  "error": "Cannot convert 'celsius' (Temperature) to 'kilogram' (Weight). Both units must belong to the same category."
}
```

---

## Supported Units

### Length
| Unit         | Key           |
|--------------|---------------|
| Meter        | `meter`       |
| Kilometer    | `kilometer`   |
| Centimeter   | `centimeter`  |
| Millimeter   | `millimeter`  |
| Mile         | `mile`        |
| Yard         | `yard`        |
| Foot         | `foot`        |
| Inch         | `inch`        |

### Temperature
| Unit        | Key          |
|-------------|--------------|
| Celsius     | `celsius`    |
| Fahrenheit  | `fahrenheit` |
| Kelvin      | `kelvin`     |

### Weight / Mass
| Unit       | Key          |
|------------|--------------|
| Kilogram   | `kilogram`   |
| Gram       | `gram`       |
| Milligram  | `milligram`  |
| Tonne      | `tonne`      |
| Pound      | `pound`      |
| Ounce      | `ounce`      |

> Unit names are **case-insensitive** — `Celsius`, `CELSIUS`, and `celsius` are all accepted.

---

## Project Structure

```
UnitConversion.sln
├── src/
│   ├── UnitConversion.API/          # HTTP layer — controllers, request/response models, input validation
│   │   ├── Controllers/
│   │   │   └── ConversionController.cs
│   │   ├── Models/
│   │   │   ├── ConversionRequest.cs
│   │   │   ├── ConversionResponse.cs
│   │   │   └── ErrorResponse.cs
│   │   ├── Validators/
│   │   │   └── ConversionRequestValidator.cs
│   │   └── Program.cs
│   │
│   └── UnitConversion.Core/         # Business logic — independent of HTTP or any delivery mechanism
│       ├── Models/
│       │   ├── UnitCategory.cs
│       │   ├── UnitDefinition.cs
│       │   └── ConversionResult.cs
│       ├── Registry/
│       │   └── UnitRegistry.cs      # All unit definitions live here
│       ├── Services/
│       │   ├── IConversionService.cs
│       │   └── ConversionService.cs
│       └── Validators/
│           └── ConversionValidator.cs
│
└── tests/
    └── UnitConversion.Tests/        # xUnit tests
        ├── Registry/
        ├── Services/
        ├── Validators/
        └── API/                     # Integration tests using WebApplicationFactory
```

---

## Design Decisions

### Layered architecture (API + Core)

The solution is split into two projects so the business logic (`Core`) has no dependency on ASP.NET Core. This means:
- The conversion logic can be tested in complete isolation from HTTP concerns.
- If the delivery mechanism changes (e.g., gRPC, CLI, background worker), `Core` is untouched.

### Data-driven Registry pattern

Instead of a `switch` statement or a class per unit type, each unit is defined once as a record in `UnitRegistry`:

```csharp
["celsius"] = new("celsius", UnitCategory.Temperature, Factor: 1.0, Offset: 273.15)
```

**Adding a new unit requires adding one line of data — no code changes.** This makes the system naturally scalable to hundreds of units.

### Universal conversion formula

All conversions go through a shared two-step algorithm:

```
1. valueInBase = value × fromFactor + fromOffset   (convert to base unit)
2. result      = (valueInBase − toOffset) / toFactor  (convert to target unit)
```

Each unit category has one designated base unit (meter, kelvin, kilogram). This reduces N² pairwise conversion definitions down to N definitions.

### Two-layer validation

| Layer        | Tool             | Responsibility                                          |
|--------------|------------------|---------------------------------------------------------|
| `API`        | FluentValidation | Input shape — are required fields present?              |
| `Core`       | ConversionValidator | Business rules — does the unit exist? same category? |

Business rule validation lives in `Core` because these rules apply regardless of how the API is called.

### Why `POST /api/conversion/convert`?

A JSON body is more structured than query parameters, easier to validate, and more natural to extend (e.g., adding optional precision or rounding fields in future without breaking the contract).

### Hardcoded unit data

Units are hardcoded intentionally for this version. The `UnitRegistry` is a single class — when persistence is needed, only the data source changes, not the conversion algorithm or API contract.

---

## Running Tests

```bash
dotnet test
```

The test suite includes:

- **Unit tests** — `UnitRegistry`, `ConversionService`, `ConversionValidator`
- **Integration tests** — full HTTP request/response cycle via `WebApplicationFactory`

```
Total tests: 42 — Passed: 42
```
