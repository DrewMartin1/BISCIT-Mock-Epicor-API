# BISCIT Client Engagement Portal — Mock Epicor API

A simulated Epicor ERP API built for development and demonstration purposes. It exposes endpoints that return customer order data and accept delivery schedule updates, without requiring access to a real Epicor system.

---

## Architecture

```
Engagement API
        |
        V
Mock Epicor API (this repo)
```

This mirrors a real production architecture where clients never communicate directly with an ERP system.

---

## Purpose

- Simulate an Epicor ERP backend for development and testing
- Return mocked order and customer data
- Accept delivery schedule updates as a proof of concept
- Allow the Engagement API to be developed and tested without a real Epicor licence

---

## Tech Stack

| Technology | Purpose |
|---|---|
| ASP.NET Core | Web API framework |
| C# | Language |
| REST | API communication style |

---

## Prerequisites

- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Git](https://git-scm.com/)

---

## Installation

```bash
# Clone the repository
git clone https://github.com/DrewMartin1/BISCIT-Mock-Epicor-API.git

# Restore packages
dotnet restore

# Run
dotnet run
```

---

## Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/orders/{userId}` | Returns all orders for a user |
| GET | `/orders/{userId}/{orderId}` | Returns details for a specific order |
| POST | `/orders/{orderId}/delivery-date` | Schedules a delivery date |

> Endpoint paths may vary — refer to the controller files for the exact routes.

---

## Data

All data is mocked in-memory. No persistent database is included. Delivery date updates are demonstration only — in a production environment, these requests would write to a real Epicor database.

---

## Future Improvements

For a production version of this system, potential improvements include:

- SQL database with Entity Framework Core
- Repository Pattern for data access
- CQRS pattern with MediatR
- Onion Architecture for separation of concerns
- Proper Epicor API integration

---

## Related Repositories

| Repo | Description |
|---|---|
| [Frontend](https://github.com/DrewMartin1/BISCIT-Application-Project-2025) | Ionic / Angular frontend |
| [Engagement API](https://github.com/DrewMartin1/BISCIT-Engagement-API) | ASP.NET Core middleware API |

---

*Developed as part of the University of Newcastle Industry Project with BISCIT Group (2025).*
