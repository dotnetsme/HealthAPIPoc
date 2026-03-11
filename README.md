# HealthPoc - ASP.NET Core Health Checks POC

This is a Proof of Concept (POC) project demonstrating comprehensive health checks in an ASP.NET Core Web API. It showcases various health check implementations, including database connectivity, external services, system resources, and custom checks, along with a user-friendly UI for monitoring health status.

## Features

- **Multiple Health Checks**:
  - Database connectivity (SQLite and SQL Server)
  - External API health (Weather API)
  - Network folder accessibility
  - Disk storage monitoring
  - Private memory usage
  - URL group checks
  - Custom sample endpoint health check

- **HealthChecks UI**: A web-based dashboard for visualizing health check results with historical data
- **Notifications**: Webhook integrations for Microsoft Teams and email alerts on health failures
- **SQLite Storage**: Persistent storage for both application data and health check history
- **Swagger/OpenAPI**: API documentation and testing interface
- **Todo API**: Sample CRUD operations to demonstrate database integration

## Prerequisites

- .NET 8.0 SDK
- SQLite (automatically handled by Entity Framework Core)
- Optional: SQL Server for additional health check (configured in appsettings.json)

## Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/dotnetsme/HealthAPIPoc.git
   cd HealthPoc
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Run database migrations:
   ```bash
   dotnet ef database update --context TodoDbContext
   ```

4. Configure settings in `appsettings.json`:
   - Update connection strings as needed
   - Configure webhook URLs for Teams notifications
   - Set up email settings for notifications

5. Build the project:
   ```bash
   dotnet build
   ```

## Usage

1. Run the application:
   ```bash
   dotnet run
   ```

2. Access the API:
   - Swagger UI: `https://localhost:5001/swagger`
   - HealthChecks UI: `https://localhost:5001/healthchecks-ui`
   - Health endpoints:
     - `/health` - All health checks
     - `/health/ready` - Readiness checks (tagged with "ready")
     - `/health/live` - Liveness check (always healthy)
     - `/health/sample` - Sample endpoint check

3. Test the Todo API:
   - GET `/api/todos` - Get all todos
   - POST `/api/todos` - Create a new todo
   - PUT `/api/todos/{id}` - Update a todo
   - DELETE `/api/todos/{id}` - Delete a todo

## Project Structure

```
HealthPoc/
??? Controllers/
?   ??? NotificationsController.cs    # Handles email notifications
?   ??? SampleController.cs           # Sample API endpoints
?   ??? TodosController.cs            # Todo CRUD operations
??? Data/
?   ??? TodoDbContext.cs              # Entity Framework DbContext
??? HealthChecks/
?   ??? ExternalWeatherApiHealthCheck.cs    # External API health check
?   ??? NetworkFolderHealthCheck.cs         # Network folder accessibility check
?   ??? SampleEndpointHealthCheck.cs        # Custom sample endpoint check
??? Models/
?   ??? NetworkFolderSettings.cs      # Configuration for network folder
?   ??? Todo.cs                       # Todo entity model
??? Services/
?   ??? EmailService.cs               # Email sending service
?   ??? IEmailService.cs              # Email service interface
?   ??? EmailSettings.cs              # Email configuration
?   ??? NetworkFolderSettings.cs      # Network folder configuration
??? appsettings.json                  # Application configuration
??? Program.cs                        # Application entry point and configuration
??? HealthPoc.csproj                  # Project file
```

## Configuration

Key configuration sections in `appsettings.json`:

- **ConnectionStrings**: Database connections for SQLite and SQL Server
- **Webhooks**: Teams webhook URL for notifications
- **Email**: SMTP settings for email notifications
- **NetworkFolder**: Path to network folder for health checks

For production, consider using user secrets or environment variables for sensitive data.

## Health Checks Explained

- **ef-core**: Checks Entity Framework Core database connectivity
- **sql-server**: Monitors SQL Server database health
- **external-weather-api**: Tests external weather API availability
- **network-folder**: Verifies network folder accessibility
- **disk-storage**: Monitors disk space on C: drive
- **private-memory**: Checks private memory usage
- **sample-external-uri**: Tests external URL availability
- **sample-endpoint**: Custom health check for sample endpoint

## Notifications

The application supports webhook notifications for health check failures:

- **Teams**: Sends adaptive cards to Microsoft Teams channels
- **Email**: Sends HTML emails with detailed failure information

Configure webhook URLs in `appsettings.json` to enable notifications.

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Technologies Used

- ASP.NET Core 8.0
- Entity Framework Core 8.0
- SQLite
- HealthChecks libraries
- Swagger/OpenAPI
- MailKit for email
- Microsoft Teams webhooks</content>
<parameter name="filePath">README.md