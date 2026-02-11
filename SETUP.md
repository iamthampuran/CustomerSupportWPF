# Setup Guide - Customer Support WPF Application

## Quick Start Guide

Follow these steps to get the application running on your Windows machine.

## Prerequisites

### Required Software

1. **Windows Operating System**
   - Windows 10 or Windows 11
   - 64-bit recommended

2. **.NET 8.0 SDK or Runtime**
   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Choose "Download .NET 8.0 SDK" (for development) or ".NET Desktop Runtime" (for running only)
   - Run the installer and follow the prompts

3. **Visual Studio 2022** (Recommended) OR **Visual Studio Code**
   - Visual Studio 2022 Community (Free): https://visualstudio.microsoft.com/downloads/
   - During installation, select:
     - ".NET desktop development" workload
     - "Windows Forms and WPF" components

4. **Backend API Running**
   - The Customer Support System API must be running
   - Default URL: `http://localhost:7084`
   - Repository: https://github.com/iamthampuran/CustomerSupportSystem

## Installation Steps

### Step 1: Extract the ZIP File

1. Extract the `CustomerSupportWPF.zip` file to a folder
2. Navigate to the extracted folder

### Step 2: Verify .NET Installation

Open Command Prompt or PowerShell and run:

```bash
dotnet --version
```

You should see version 8.0.x or higher.

### Step 3: Open the Project

**Option A: Using Visual Studio 2022**

1. Double-click `CustomerSupportWPF.sln`
2. Wait for Visual Studio to load and restore NuGet packages
3. If prompted to restore packages, click "Restore"

**Option B: Using Visual Studio Code**

1. Open Visual Studio Code
2. File → Open Folder → Select the CustomerSupportWPF folder
3. Install recommended C# extension if prompted
4. Open integrated terminal (Ctrl + `)

### Step 4: Restore NuGet Packages

**If using Visual Studio:** This happens automatically

**If using command line:**

```bash
dotnet restore
```

### Step 5: Configure API Endpoint (Optional)

If your API is running on a different URL:

1. Open `Services/ApiService.cs`
2. Find line ~19:
   ```csharp
   _httpClient.BaseAddress = new Uri("http://localhost:7084/api/");
   ```
3. Change the URL to match your API endpoint
4. Save the file

### Step 6: Build the Project

**Using Visual Studio:**
- Press `Ctrl + Shift + B` or
- Build → Build Solution

**Using Command Line:**
```bash
dotnet build
```

Wait for the build to complete. You should see "Build succeeded" with 0 errors.

### Step 7: Run the Application

**Using Visual Studio:**
- Press `F5` (Debug mode) or
- Press `Ctrl + F5` (Without debugging)

**Using Command Line:**
```bash
dotnet run
```

### Step 8: First Time Setup

1. **Ensure API is Running**
   - Start your backend API before launching the WPF app
   - Verify it's accessible at the configured URL

2. **Create Your First Account**
   - Click "Create Account" on the login screen
   - Enter a username and password (min 6 characters)
   - Click "Create Account" button
   - Wait for success message

3. **Login**
   - Enter your credentials
   - Click "Sign In"
   - You'll be redirected to the main dashboard

## Project Structure

```
CustomerSupportWPF/
│
├── CustomerSupportWPF.sln          # Visual Studio Solution
├── CustomerSupportWPF.csproj       # Project file
├── README.md                        # Main documentation
├── SETUP.md                         # This file
│
├── Models/                          # Data models
│   ├── User.cs
│   ├── Ticket.cs
│   ├── TicketDetails.cs
│   ├── LoginRequest.cs
│   ├── LoginResponse.cs
│   ├── CreateTicketRequest.cs
│   ├── UpdateTicketRequest.cs
│   └── ApiError.cs
│
├── ViewModels/                      # MVVM ViewModels
│   ├── BaseViewModel.cs
│   ├── RelayCommand.cs
│   ├── LoginViewModel.cs
│   ├── MainViewModel.cs
│   ├── CreateTicketViewModel.cs
│   ├── TicketDetailsViewModel.cs
│   └── UserManagementViewModel.cs
│
├── Views/                           # XAML Views
│   ├── LoginWindow.xaml/.cs
│   ├── MainWindow.xaml/.cs
│   ├── CreateTicketWindow.xaml/.cs
│   ├── TicketDetailsWindow.xaml/.cs
│   └── UserManagementWindow.xaml/.cs
│
├── Services/                        # Business services
│   ├── ApiService.cs               # HTTP client
│   ├── AuthService.cs              # Authentication
│   ├── TicketService.cs            # Ticket operations
│   └── NavigationService.cs        # Navigation
│
├── Converters/                      # Value converters
│   ├── BooleanToVisibilityConverter.cs
│   ├── PriorityColorConverter.cs
│   └── StatusColorConverter.cs
│
├── Styles/                          # XAML styles
│   └── GlassStyles.xaml            # Liquid Glass theme
│
└── App.xaml/.cs                     # Application entry point
```

## Troubleshooting

### Build Errors

**Error: "The type or namespace 'System' could not be found"**
- Solution: Restore NuGet packages
  ```bash
  dotnet restore
  ```

**Error: "SDK not found"**
- Solution: Install .NET 8.0 SDK from Microsoft website

### Runtime Errors

**Error: "Network error. Please check your connection..."**
- Solution: Ensure the backend API is running
- Verify the API URL in `ApiService.cs` is correct
- Check Windows Firewall settings

**Error: "Session expired. Please login again."**
- Solution: Your JWT token has expired, simply login again

**Application closes immediately**
- Check Event Viewer for error details
- Ensure .NET 8.0 Desktop Runtime is installed
- Try running in Debug mode to see exceptions

### UI Issues

**Window doesn't appear**
- Check if it's appearing off-screen
- Try pressing Windows + Arrow keys to move it
- Delete any saved window position settings

**Text is too small/large**
- Windows DPI scaling can affect appearance
- Right-click app → Properties → Compatibility → Change high DPI settings

## Running from Command Line

You can also run the application directly using:

```bash
# Navigate to the bin folder after building
cd bin/Debug/net8.0-windows
./CustomerSupportWPF.exe
```

Or use:

```bash
# From project root
dotnet run
```

## Creating a Desktop Shortcut

1. Build the project in Release mode
2. Navigate to `bin/Release/net8.0-windows/`
3. Find `CustomerSupportWPF.exe`
4. Right-click → Send to → Desktop (create shortcut)

## Publishing for Distribution

To create a standalone executable:

```bash
# Self-contained (includes .NET runtime)
dotnet publish -c Release -r win-x64 --self-contained true

# Framework-dependent (requires .NET 8.0 installed)
dotnet publish -c Release -r win-x64 --self-contained false
```

The output will be in `bin/Release/net8.0-windows/win-x64/publish/`

## Default Test Users

After setting up the API with sample data, you might have these test users:

- **Admin User**: 
  - Username: `admin`
  - Password: (as configured in API)
  
- **Regular User**: 
  - Username: `user`
  - Password: (as configured in API)

Check your API documentation for default credentials.

## Features Overview

### User Features
✅ Create support tickets
✅ View own tickets
✅ Track ticket history
✅ Search tickets

### Admin Features
✅ View all tickets
✅ Assign tickets to admins
✅ Update ticket status
✅ Add comments
✅ Promote users to admin
✅ Delete tickets
✅ Dashboard statistics

## Support

For issues:
1. Check this setup guide
2. Verify all prerequisites are installed
3. Ensure the API is running
4. Check error messages in the UI
5. Look for exceptions in Visual Studio Output window

## Next Steps

After successful setup:
1. Explore the dashboard
2. Create a test ticket
3. If admin, try managing users
4. Test all features
5. Customize the UI if needed

---

**Need Help?**

- Check README.md for detailed feature documentation
- Verify your .NET version: `dotnet --version`
- Ensure API is accessible: Open browser to `http://localhost:7084/swagger`
