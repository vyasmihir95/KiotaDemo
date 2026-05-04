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
        private const string ApiKey = "0eb5655f02a9a9910180f3c0905d7c79";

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