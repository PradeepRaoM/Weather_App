# Weather App Frontend

A modern, responsive weather application built with Blazor WebAssembly and MudBlazor UI framework. This application provides real-time weather information, forecasts, and customizable settings for users.

## Features

- 🔐 **Authentication**
  - Secure login and registration
  - Protected routes
  - Session management

- 🌤️ **Weather Dashboard**
  - Current weather conditions
  - 5-day forecast
  - Detailed weather metrics
  - Location-based weather

- ⚙️ **User Settings**
  - Temperature unit preferences (Celsius/Fahrenheit)
  - Wind speed unit preferences (km/h/mph)
  - Default location settings
  - Display preferences

- 🎨 **Modern UI**
  - Clean and intuitive interface
  - Responsive design
  - Material Design components
  - Dark/Light theme support

## Technology Stack

- **Frontend Framework**: Blazor WebAssembly
- **UI Framework**: MudBlazor
- **Authentication**: Supabase
- **State Management**: Built-in Blazor state management
- **Styling**: MudBlazor components and CSS

## Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- Node.js (for development)
- A Supabase account and project

### Installation

1. Clone the repository:
   ```bash
   git clone [repository-url]
   cd Weather_App_Frontend
   ```

2. Install dependencies:
   ```bash
   dotnet restore
   ```

3. Configure Supabase:
   - Create a new Supabase project
   - Update the Supabase configuration in `wwwroot/appsettings.json`:
     ```json
     {
       "Supabase": {
         "Url": "your-supabase-url",
         "ApiKey": "your-supabase-anon-key"
       }
     }
     ```

4. Run the application:
   ```bash
   dotnet run
   ```

5. Open your browser and navigate to `https://localhost:5001`

## Project Structure

```
Weather_App_Frontend/
├── Pages/                 # Blazor pages
│   ├── Dashboard.razor   # Main weather dashboard
│   ├── Login.razor       # Login page
│   ├── Register.razor    # Registration page
│   ├── Settings.razor    # User settings
│   └── Index.razor       # Root page with redirects
├── Services/             # Application services
│   ├── SupabaseService.cs
│   └── WeatherService.cs
├── Shared/              # Shared components
│   └── NavMenu.razor
├── wwwroot/            # Static files
│   └── appsettings.json
└── Program.cs         # Application entry point
```

## Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Acknowledgments

- MudBlazor for the amazing UI components
- Supabase for authentication services
- OpenWeather API for weather data 