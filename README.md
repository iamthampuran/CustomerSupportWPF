# Customer Support Ticket System - WPF Client

A modern, feature-rich Windows desktop application for managing customer support tickets, built with WPF, .NET 8.0, and a beautiful "Liquid Glass" UI design.

![.NET 8.0](https://img.shields.io/badge/.NET-8.0-blue)
![WPF](https://img.shields.io/badge/WPF-Windows-blue)
![MVVM](https://img.shields.io/badge/Pattern-MVVM-green)

## 🎨 Features

### User Features
- ✅ **Secure Authentication** - Login and registration with JWT token-based authentication
- ✅ **Create Tickets** - Submit support tickets with subject, description, and priority
- ✅ **View Tickets** - See all your submitted tickets with detailed information
- ✅ **Track History** - View complete ticket history including status changes and comments
- ✅ **Modern UI** - Beautiful glassmorphism design inspired by iOS

### Admin Features
- ✅ **View All Tickets** - Access to all tickets across the system
- ✅ **Assign Tickets** - Assign tickets to admin users
- ✅ **Update Status** - Change ticket status (Open → In Progress → Closed)
- ✅ **Add Comments** - Communicate with users through ticket comments
- ✅ **User Management** - Promote regular users to admin role
- ✅ **Delete Tickets** - Remove tickets from the system
- ✅ **Dashboard Statistics** - Real-time overview of ticket counts by status

## 🏗️ Architecture

This application follows the **MVVM (Model-View-ViewModel)** pattern with clean separation of concerns:

```
CustomerSupportWPF/
├── Models/              # Data models matching API responses
├── ViewModels/          # Business logic and data binding
├── Views/               # XAML UI definitions
├── Services/            # API communication and business services
├── Converters/          # Value converters for data binding
├── Styles/              # XAML resource dictionaries
└── Helpers/             # Utility classes
```

### Key Components

- **ApiService**: Core HTTP client for all API communication
- **AuthService**: Authentication and user management
- **TicketService**: Ticket CRUD operations
- **NavigationService**: Window and dialog navigation
- **ViewModels**: Implement INotifyPropertyChanged for reactive UI updates

## 🎯 Technology Stack

- **Framework**: .NET 8.0
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Pattern**: MVVM with INotifyPropertyChanged
- **HTTP Client**: HttpClient with async/await
- **JSON**: Newtonsoft.Json
- **DI**: Microsoft.Extensions.DependencyInjection
- **Styling**: Custom XAML styles with glassmorphism effects

## 📋 Prerequisites

- Windows 10/11
- .NET 8.0 SDK or Runtime
- Visual Studio 2022 (recommended) or Visual Studio Code
- Running instance of the Customer Support API (default: http://localhost:7084)

## 🚀 Getting Started

### 1. Configure API Endpoint

The application is configured to connect to `http://localhost:7084/api/` by default.

To change the API endpoint, edit `Services/ApiService.cs`:

```csharp
_httpClient.BaseAddress = new Uri("http://your-api-url/api/");
```

### 2. Build the Project

**Using Visual Studio:**
1. Open `CustomerSupportWPF.sln`
2. Build → Build Solution (Ctrl+Shift+B)
3. Press F5 to run

**Using Command Line:**
```bash
cd CustomerSupportWPF
dotnet restore
dotnet build
dotnet run
```

### 3. First Run

1. **Start the API** - Ensure your backend API is running
2. **Launch the Application** - The login window will appear
3. **Create Account** - Click "Create Account" to register a new user
4. **Login** - Use your credentials to sign in

## 📱 Application Screens

### 1. Login Screen
- Clean, modern authentication interface
- Username and password fields
- Register new accounts
- Loading indicators during authentication

### 2. Dashboard (Main Window)
- **Statistics Cards**: Total, Open, In Progress, and Closed ticket counts
- **Ticket List**: DataGrid with all tickets (role-based filtering)
- **Search**: Real-time search across ticket number, subject, status, and priority
- **Actions**: Create new ticket, refresh list
- **User Management**: Admin-only button to promote users

### 3. Create Ticket
- Subject input
- Multi-line description
- Priority selection (Low, Medium, High)
- Validation and error handling
- Loading state during submission

### 4. Ticket Details
- Complete ticket information
- Priority and status badges with color coding
- Full history timeline with status changes and comments
- **Admin Panel** (Admin only):
  - Assign to admin dropdown
  - Change status dropdown
  - Add comment section
  - Save changes button
  - Delete ticket button

### 5. User Management (Admin Only)
- List of all regular users
- Dropdown selection
- Promote to admin functionality
- Confirmation dialogs

## 🎨 UI Design - Liquid Glass Theme

The application features a modern "Liquid Glass" design with:

- **Glassmorphism Effects**: Semi-transparent panels with blur
- **Smooth Animations**: Fade-in effects and transitions
- **Rounded Corners**: Consistent 8-16px border radius
- **Color Palette**:
  - Primary: Indigo (#6366F1)
  - Success: Green (#22C55E)
  - Warning: Amber (#FBBF24)
  - Error: Red (#EF4444)
  - Background: Dark blue (#0F172A)
  - Surface: Slate (#1E293B)
- **Typography**: Modern, clean fonts with proper hierarchy
- **Shadows**: Soft drop shadows for depth
- **Loading States**: Beautiful loading overlays with emoji indicators

## 🔒 Security

- **JWT Authentication**: Secure token-based authentication
- **In-Memory Token Storage**: Tokens stored securely in memory
- **Automatic Token Injection**: Bearer token added to all authenticated requests
- **401 Handling**: Automatic logout and redirect on unauthorized access
- **Password Security**: Password fields use PasswordBox control

## 🔧 Configuration

### API Endpoint
Located in `Services/ApiService.cs`:
```csharp
_httpClient.BaseAddress = new Uri("http://localhost:7084/api/");
```

### Dependency Injection
Configured in `App.xaml.cs`:
```csharp
services.AddHttpClient<ApiService>();
services.AddSingleton<ApiService>();
services.AddSingleton<AuthService>();
services.AddSingleton<TicketService>();
services.AddSingleton<NavigationService>();
```

## 📊 Error Handling

The application includes comprehensive error handling:

- **Network Errors**: User-friendly messages for connection issues
- **API Errors**: Displays server-side validation errors
- **Unauthorized Access**: Automatic session expiration handling
- **Validation**: Client-side validation for required fields
- **Try-Catch**: All async operations wrapped in exception handlers

## 🎯 Key Features Implementation

### Loaders and Loading States
Every API call includes:
- Visual loading overlay
- Disabled buttons during operations
- Loading emoji indicators (⏳)
- Loading text descriptions

### Real-time Search
- Instant filtering as you type
- Searches across multiple fields
- Case-insensitive matching

### Role-Based UI
- Dynamic visibility based on user role
- Admin-only features properly hidden
- Appropriate permissions enforcement

### Responsive Data Binding
- Two-way binding for form inputs
- Automatic UI updates on data changes
- Observable collections for lists

## 🐛 Troubleshooting

### Application won't start
- Ensure .NET 8.0 is installed
- Check that all NuGet packages are restored

### Can't connect to API
- Verify API is running on the configured endpoint
- Check firewall settings
- Ensure API URL is correct in ApiService.cs

### Login fails
- Verify credentials are correct
- Check API is responding
- Look for error messages in the UI

### No tickets showing
- Ensure you're logged in
- Try clicking the Refresh button
- Check that tickets exist in the database

## 📦 NuGet Packages

- `Microsoft.Extensions.DependencyInjection` - Dependency injection
- `Microsoft.Extensions.Http` - HTTP client factory
- `Newtonsoft.Json` - JSON serialization
- `CommunityToolkit.Mvvm` - MVVM helpers

## 🚀 Future Enhancements

Potential improvements:
- Real-time notifications using SignalR
- Ticket attachments
- Advanced filtering and sorting
- Export tickets to CSV/PDF
- Dark/Light theme toggle
- Offline mode with sync
- Multi-language support

## 📄 License

This project is part of a technical assignment for demonstrating WPF and API integration skills.

## 👨‍💻 Development

Built with ❤️ using:
- Visual Studio 2022
- .NET 8.0
- WPF XAML Designer
- MVVM Pattern
- Modern UI/UX principles

## 🤝 Support

For issues or questions:
1. Check the API is running correctly
2. Verify all prerequisites are met
3. Review error messages in the UI
4. Check application logs

---

**Note**: This application requires the Customer Support System API to be running. Please ensure the backend API is accessible before launching the application.
