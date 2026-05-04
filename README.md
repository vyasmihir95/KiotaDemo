# Learning Microsoft Kiota with .NET

This project demonstrates how to use Microsoft Kiota to generate API clients for .NET applications. In this tutorial, we built a weather application that uses the OpenWeatherMap API.

## Prerequisites

- .NET SDK (version 6.0 or later)
- OpenWeatherMap API key (sign up at https://openweathermap.org/)

## Step-by-Step Guide

### 1. Set up the Development Environment

```bash
# Check .NET version
dotnet --version

# Install Kiota CLI tool
dotnet tool install --global Microsoft.OpenApi.Kiota

# Verify Kiota installation
kiota --version
```

### 2. Create a New .NET Project

```bash
# Create a directory for the project
mkdir KiotaDemo
cd KiotaDemo

# Create a new console application
dotnet new console
```

### 3. Install Required Packages

```bash
# Add core Kiota packages
dotnet add package Microsoft.Kiota.Abstractions
dotnet add package Microsoft.Kiota.Http.HttpClientLibrary
dotnet add package Microsoft.Kiota.Serialization.Json
dotnet add package Microsoft.Kiota.Serialization.Text
dotnet add package Microsoft.Kiota.Authentication.Basic

# Add serialization packages (added later when needed)
dotnet add package Microsoft.Kiota.Serialization.Form
dotnet add package Microsoft.Kiota.Serialization.Multipart

# Add Spectre.Console for enhanced UI
dotnet add package Spectre.Console
```

### 4. Create OpenAPI Specification

```bash
# Create a directory for the OpenAPI spec
mkdir -p openapi
```

Create a file `openapi/openweathermap-fixed.yaml` with the OpenAPI specification for the OpenWeatherMap API. The specification includes:

- API endpoints
- Request parameters
- Response schemas
- Authentication requirements

### 5. Generate API Client using Kiota

```bash
# Generate the client code
kiota generate -d openapi/openweathermap-fixed.yaml -l CSharp -n KiotaDemo.ApiClient -o ApiClient
```

### 6. Implement Authentication

Create a file `ApiKeyAuthenticationProvider.cs` with a custom authentication provider for API key authentication:

```csharp
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;

namespace KiotaDemo
{
    public class ApiKeyAuthenticationProvider : IAuthenticationProvider
    {
        private readonly string _apiKey;
        private readonly string _parameterName;

        public ApiKeyAuthenticationProvider(string apiKey, string parameterName = "appid")
        {
            _apiKey = apiKey;
            _parameterName = parameterName;
        }

        public Task AuthenticateRequestAsync(RequestInformation request, Dictionary<string, object>? additionalAuthenticationContext = null, CancellationToken cancellationToken = default)
        {
            request.QueryParameters[_parameterName] = _apiKey;
            return Task.CompletedTask;
        }

        public string? GetAuthorizationToken(Uri uri, Dictionary<string, object>? additionalAuthenticationContext = null, CancellationToken cancellationToken = default)
        {
            return null; // Not used for query parameter authentication
        }
    }
}
```

### 7. Create the Console Application

Update `Program.cs` to use the generated API client with Spectre.Console for enhanced UI:

```csharp
using System;
using System.Threading.Tasks;
using KiotaDemo.ApiClient;
using KiotaDemo.ApiClient.Weather;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Serialization.Json;
using Spectre.Console;

namespace KiotaDemo
{
    class Program
    {
        // Replace with your actual API key
        private const string ApiKey = "YOUR_API_KEY";

        static async Task Main(string[] args)
        {
            try
            {
                AnsiConsole.Write(
                    new FigletText("Weather API")
                        .LeftJustified()
                        .Color(Color.Blue));

                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine("[bold]OpenWeatherMap API Client Demo using Kiota[/]");
                AnsiConsole.WriteLine();

                // Create the authentication provider with your API key
                var authProvider = new ApiKeyAuthenticationProvider(ApiKey);

                // Create the API client
                var httpClient = new HttpClient();
                var requestAdapter = new HttpClientRequestAdapter(authProvider, httpClient: httpClient);
                var client = new KiotaDemo.ApiClient.ApiClient(requestAdapter);

                // Ask for a city name
                var cityName = AnsiConsole.Prompt(
                    new TextPrompt<string>("[green]Enter a city name:[/] (e.g., London,uk)")
                        .DefaultValue("London,uk")
                        .PromptStyle("green"));

                await AnsiConsole.Status()
                    .StartAsync("Fetching weather data...", async ctx => 
                    {
                        ctx.Spinner(Spinner.Known.Dots);
                        ctx.SpinnerStyle(Style.Parse("green"));

                        // Call the API
                        var weatherResponse = await client.Weather.GetAsync(requestConfiguration => {
                            requestConfiguration.QueryParameters.Q = cityName;
                            requestConfiguration.QueryParameters.UnitsAsGetUnitsQueryParameterType = GetUnitsQueryParameterType.Metric;
                        });

                        // Create a table
                        var table = new Table();
                        table.Title = new TableTitle($"[bold yellow]Weather for {weatherResponse?.Name}, {weatherResponse?.Sys?.Country}[/]");
                        table.Border(TableBorder.Rounded);
                        table.Expand();

                        // Add columns
                        table.AddColumn(new TableColumn("[blue]Property[/]").Centered());
                        table.AddColumn(new TableColumn("[green]Value[/]").Centered());

                        // Add rows
                        if (weatherResponse?.Weather != null && weatherResponse.Weather.Count > 0)
                        {
                            table.AddRow("Condition", $"{weatherResponse.Weather[0].Main} - {weatherResponse.Weather[0].Description}");
                        }

                        table.AddRow("Temperature", $"{weatherResponse?.Main?.Temp}°C");
                        table.AddRow("Feels Like", $"{weatherResponse?.Main?.FeelsLike}°C");
                        table.AddRow("Humidity", $"{weatherResponse?.Main?.Humidity}%");
                        table.AddRow("Wind Speed", $"{weatherResponse?.Wind?.Speed} m/s");
                        table.AddRow("Pressure", $"{weatherResponse?.Main?.Pressure} hPa");
                        table.AddRow("Visibility", $"{weatherResponse?.Visibility} meters");

                        // Render the table
                        AnsiConsole.WriteLine();
                        AnsiConsole.Write(table);
                    });
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[bold red]Error:[/] {ex.Message}");
                if (ex.InnerException != null)
                {
                    AnsiConsole.MarkupLine($"[bold red]Inner Error:[/] {ex.InnerException.Message}");
                }
            }

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[dim]Press any key to exit...[/]");
            Console.ReadKey();
        }
    }
}
```

### 8. Build and Run the Application

```bash
# Build the application
dotnet build

# Run the application
dotnet run
```

## Key Concepts Learned

1. **Kiota CLI**: Used to generate API clients from OpenAPI specifications
2. **OpenAPI Specifications**: Define the structure and behavior of REST APIs
3. **Authentication**: Implemented custom authentication for API key-based services
4. **Request Configuration**: Used request configurations to set query parameters
5. **Null Safety**: Added null checks to handle potential null references
6. **Spectre.Console**: Enhanced the console UI with tables, colors, and interactive prompts

## Next Steps

- Explore more advanced Kiota features
- Add caching to improve performance
- Implement error handling and retry logic
- Create a more complex application with multiple API endpoints

## Resources

- [Microsoft Kiota Documentation](https://learn.microsoft.com/en-us/openapi/kiota/)
- [OpenWeatherMap API Documentation](https://openweathermap.org/api)
- [Spectre.Console Documentation](https://spectreconsole.net/)