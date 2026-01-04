# Hotel Booking System

A comprehensive hotel booking solution built with .NET 8, featuring a RESTful API, a web-based client (MVC), a desktop client (WPF), and a sample frontend implementation.

## 📂 Project Structure

The solution consists of four main projects:

1.  **HotelBookingAPI**: The core backend REST API built with ASP.NET Core 8. It handles business logic, database interactions, authentication (JWT), and payments (VNPAY).
2.  **HotelBookingMVC**: An ASP.NET Core MVC web application serving as the primary user interface for customers and administrators.
3.  **HotelBookingDesktop**: A WPF (Windows Presentation Foundation) desktop application, designed for staff and administrative tasks.
4.  **SampleFE**: A Razor Pages application demonstrating alternative frontend implementation patterns.

## 🚀 Prerequisites

*   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or LocalDB)
*   Visual Studio 2022 (recommended) or VS Code

## 🛠️ Setup & Installation

### 1. Database Configuration

The project uses Entity Framework Core with SQL Server.

1.  Open `HotelBookingAPI/appsettings.json`.
2.  Verify the connection string in `ConnectionStrings:Default`. By default, it points to a local instance:
    ```json
    "Default": "Server=.;Database=HotelBookingManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
    ```
3.  Apply database migrations to create the database and seed initial data:
    ```bash
    cd HotelBookingAPI
    dotnet ef database update
    ```
    *Note: The API automatically attempts to migrate the database and seed default users on startup.*

### 2. Running the Application

You need to run the API project first, as other clients depend on it.

#### Start the API
```bash
cd HotelBookingAPI
dotnet run
```
*   **URL**: `https://localhost:7019`
*   **Swagger UI**: `https://localhost:7019/swagger`

#### Start the MVC Client
```bash
cd HotelBookingMVC
dotnet run
```
*   **URL**: `https://localhost:7105`

#### Start the Desktop Client
Open the solution in Visual Studio and set `HotelBookingDesktop` as the startup project, or run:
```bash
cd HotelBookingDesktop
dotnet run
```

#### Start the Sample Frontend
```bash
cd SampleFE
dotnet run
```
*   **URL**: `https://localhost:7286`

## 🔑 Default Credentials

The system is seeded with the following accounts for testing purposes:

| Role | Username | Password |
| :--- | :--- | :--- |
| **Admin** | `admin` | `admin` |
| **Customer** | `customer` | `customer` |
| **Staff** | `staff` | `staff` |

## ⚙️ Key Configurations

*   **Authentication**: Uses JWT Bearer tokens. Settings can be modified in `HotelBookingAPI/appsettings.json` under the `Jwt` section.
*   **Payment**: Integrated with VNPAY (Sandbox environment). Configuration is located in `HotelBookingAPI/appsettings.json` under `Vnpay`.
*   **CORS**: The API is configured to allow requests from `localhost` origins to support the local frontend applications.

## 📝 Features

*   **User Management**: Role-based access control (Admin, Customer, Staff).
*   **Booking System**: Room search, reservation, and management.
*   **Payments**: Online payment processing via VNPAY.
*   **Real-time Updates**: SignalR integration for notifications.
*   **OData Support**: Advanced querying capabilities for specific API endpoints.
