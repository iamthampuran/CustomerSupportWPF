# Customer Support Ticket System - WPF Application

A modern Windows desktop application for managing customer support tickets with a beautiful glassmorphism UI. Built with WPF, .NET 8.0, and featuring role-based access control (Admin/User).

![.NET 8.0](https://img.shields.io/badge/.NET-8.0-blue)
![WPF](https://img.shields.io/badge/WPF-Windows-blue)
![MVVM](https://img.shields.io/badge/Pattern-MVVM-green)

---

## 📋 Table of Contents

- [Quick Start](#-quick-start)
- [Default Admin Account](#-default-admin-account)
- [Application Flow](#-application-flow)
- [User Guide](#-user-guide)
- [Admin Guide](#-admin-guide)
- [Features Overview](#-features-overview)
- [Troubleshooting](#-troubleshooting)

---

## 🚀 Quick Start

### Prerequisites

- Windows 10/11
- .NET 8.0 SDK or Runtime
- Visual Studio 2022 (recommended)
- Customer Support REST API running on `http://localhost:7084`

### Installation & Setup

1. **Clone the Repository**
   ```bash
   git clone https://github.com/iamthampuran/CustomerSupportWPF.git
   cd CustomerSupportWPF
   ```

2. **Restore Packages**
   ```bash
   dotnet restore
   ```

3. **Build Project**
   ```bash
   dotnet build
   ```

4. **Run Application**
   ```bash
   dotnet run
   ```
   Or open in Visual Studio and press `F5`

5. **Start API Backend**
   - Ensure Customer Support API is running on `http://localhost:7084`
   - Application will automatically connect

---

## 👤 Default Admin Account

When the API is first initialized, a default admin account is automatically created:

| Field | Credentials |
|-------|-------------|
| **Username** | `admin` |
| **Password** | `Admin@123` |

> ⚠️ **IMPORTANT**: Change the default admin password immediately after first login for security purposes.

---

## 🔄 Application Flow

### Overall Architecture

```
┌──────────────────────────┐
│   LOGIN WINDOW           │
├──────────────────────────┤
│ New User? → Create Acc   │
│ Existing? → Sign In      │
└──────────┬───────────────┘
           │
           ↓
     ┌────────────────┐
     │ ROLE CHECK     │
     └────────────────┘
           │
    ┌──────┴──────┐
    ↓             ↓
┌─────────┐  ┌──────────┐
│  USER   │  │  ADMIN   │
└─────────┘  └──────────┘
    │             │
    ↓             ↓
┌─────────────────────────┐
│  DASHBOARD              │
│                         │
│  USER FEATURES:         │
│  • View Own Tickets     │
│  • Create Tickets       │
│  • Add Comments         │
│  • View History         │
│                         │
│  ADMIN FEATURES:        │
│  • View ALL Tickets     │
│  • Manage Tickets       │
│  • Assign to Admins     │
│  • Manage Users         │
│  • View Statistics      │
└─────────────────────────┘
```

---

## 👥 User Guide

### For Regular Users

#### Step 1: Creating an Account

1. **Launch Application**
   - Open the Customer Support System application
   - Login window appears with username and password fields

2. **Click "Create Account" Button**
   - At the bottom of the login form, find the **"Create Account"** button
   - This is a toggle that switches the form from login mode to registration mode
   - The same window and fields are used for both login and registration

3. **Enter Registration Details**
   - **Username**: Enter your desired unique username
   - **Password**: Enter at least 6 characters
   - Requirements:
     - Username must be unique (not already taken by another user)
     - Password minimum 6 characters
     - No special character requirements

4. **Submit Registration**
   - Click the **"Create Account"** button again (it acts as "Sign Up" when in registration mode)
   - Or note: The same username/password fields from the login form are used
   - Wait for the request to complete (loading indicator shows ⏳)

5. **Confirm Success**
   - Success message appears: **"Registration successful! You can now login."**
   - Fields are cleared automatically
   - Password field is cleared for security
   - You can now use these credentials to login

**Registration Example:**
```
Username: john.doe
Password: MySecurePass123
(Click "Create Account" button to register)
```

6. **Return to Login**
   - After successful registration, the form returns to login mode
   - Enter your newly created username and password
   - Click **"Sign In"** to login

---

#### Step 2: Logging In

1. **Enter Your Credentials**
   - Username: Your registered username
   - Password: Your registered password

2. **Click "Sign In" Button**
   - Located above the "Create Account" button
   - Authenticating (⏳ Loading indicator appears)
   - Wait for authentication to complete (typically 2-3 seconds)

3. **Successful Authentication**
   - Login window closes
   - Main dashboard appears
   - You are now logged in and can access tickets

**Login Error Handling:**
- If credentials are wrong: "Invalid username or password"
- If network fails: "Network error. Please check your connection..."
- Check error message for specific issue

---

#### Step 3: Creating Support Tickets

1. **Click "Create New Ticket"**
   - Locate "Create New Ticket" button on dashboard
   - New window opens

2. **Fill Ticket Details**
   - **Subject**: Brief issue title
     - Example: "Cannot reset password"
   - **Description**: Detailed problem description
     - Example: "I've tried resetting my password multiple times but keep getting an error"
   - **Priority**: Select one:
     - 🔵 Low - Non-urgent issues
     - 🟡 Medium (default) - Standard priority
     - 🔴 High - Critical/urgent issues

3. **Submit Ticket**
   - Click "Create Ticket" button
   - Success message appears
   - New ticket added to your list
   - Ticket receives unique number (e.g., #001)

**Complete Example:**
```
Subject: Login not working with Google account
Description: When I try to login using Google OAuth, 
the page redirects back to login without any error message. 
This started happening today around 2 PM. I've tried 
clearing cache and using incognito mode - same issue.
Priority: High
```

---

#### Step 4: Viewing Your Tickets

1. **Dashboard Display**
   - Main window shows all your tickets in a table
   - Columns: Ticket #, Subject, Status, Priority, Created Date

2. **Status Indicators**
   - 🟢 **Open** - New ticket, awaiting admin response
   - 🟡 **In Progress** - Admin is working on it
   - ✅ **Closed** - Issue resolved

3. **Priority Colors**
   - 🔵 Low Priority - Blue
   - 🟡 Medium Priority - Yellow
   - 🔴 High Priority - Red

---

#### Step 5: Viewing Ticket Details & Adding Comments

1. **Open Ticket**
   - Click any ticket in the dashboard list
   - Ticket Details window opens

2. **View Information**
   - Ticket number and subject
   - Full description
   - Current status
   - Assigned admin (if any)
   - Priority level

3. **Review History**
   - Scroll down to see complete history
   - View all status changes
   - See all comments with timestamps
   - See who made each update

4. **Add Comment**
   - Find "Add Comment" section
   - Type your message in text area
   - Click "Add Comment" button
   - Comment posts immediately
   - Updates visible to admins

5. **Close Window**
   - Click "✕" button to return to dashboard

**Comment Example:**
```
Hi, I installed the new version you mentioned but 
the issue still persists. Any other solutions to try? Thanks!
```

---

#### Step 6: Searching & Filtering

1. **Use Search Bar**
   - At top of dashboard: Search field
   - Searches across:
     - Ticket numbers
     - Subjects
     - Status values
     - Priority levels

2. **Example Searches**
   - Search "#001" → Find specific ticket
   - Search "Login" → Find all "Login" related tickets
   - Search "High" → Find high priority tickets
   - Search "Closed" → Find resolved tickets

3. **Real-time Results**
   - Results update as you type
   - No need to press Enter

---

#### Step 7: Logging Out

1. **Dashboard Logout**
   - Click "Logout" button
   - Returns to login screen

2. **After Logout**
   - You can login again
   - Your session is ended
   - JWT token is cleared

---

## 👨‍💼 Admin Guide

### For Administrators

#### Step 1: Admin Login

**Default Credentials:**
- Username: `admin`
- Password: `Admin@123`

**First Time Setup:**
```
1. Launch application
2. Username field: admin
3. Password field: Admin@123
4. Click "Sign In"
5. Enter main dashboard
```

**⚠️ SECURITY**: Change default password immediately after first login

---

#### Step 2: Admin Dashboard Features

1. **Statistics Cards**
   - **Total Tickets**: Count of all tickets in system
   - **Open Tickets**: Tickets awaiting response
   - **In Progress**: Currently being worked on
   - **Closed Tickets**: Resolved/completed

2. **Ticket List**
   - Shows ALL system tickets (not just own)
   - View tickets from all users
   - Search and filter available
   - Click any ticket to manage

3. **Admin-Only Buttons**
   - "Create New Ticket" - Create on behalf of users
   - "Manage Users" - Promote users to admin
   - "Logout" - End session

---

#### Step 3: Managing Tickets

**Complete Workflow:**

1. **Open Ticket**
   - Click any ticket in list
   - Ticket Details window opens

2. **Assign to Admin**
   - Find "Assign to Admin" dropdown
   - Select admin (can select yourself)
   - Saves automatically

3. **Update Status**
   - Find "Change Status" dropdown
   - Options: Open → In Progress → Closed
   - Select appropriate status

4. **Add Admin Comment**
   - Use "Add Comment" section
   - Type professional response
   - Visible to user immediately

5. **Save Changes**
   - Click "Save Changes" button
   - All updates saved
   - User notified (if notifications enabled)

**Admin Workflow Example:**
```
1. User created: "App crashes on startup"
2. Admin views ticket
3. Admin assigns to themselves
4. Admin comments: "Reproducing issue now"
5. Admin updates: Status → "In Progress"
6. Admin saves changes
7. (Work on fix externally)
8. Admin updates: Status → "Closed"
9. Admin comments: "Fixed in v2.1.5, deploy now"
10. Admin saves changes
11. User sees "Closed" status and solution comment
```

---

#### Step 4: User Management

1. **Open User Management**
   - On dashboard, click "Manage Users" button
   - User Management window opens
   - See list of all regular users

2. **View Users**
   - All non-admin users displayed
   - See usernames and creation info

3. **Promote to Admin**
   - Select user from list
   - Click "Promote to Admin" button
   - Confirmation dialog appears
   - User is now admin

4. **New Admin Permissions**
   - Promoted users can:
     - View all tickets
     - Manage any ticket
     - Assign tickets
     - View statistics
     - Promote other users
     - Delete tickets

**Promotion Example:**
```
1. Manager Jane created account
2. Admin needs to promote Jane
3. Open Manage Users
4. Select "jane_manager"
5. Click "Promote to Admin"
6. Confirm in dialog
7. Jane now has full admin access
8. Jane can manage tickets and users
```

---

#### Step 5: Deleting Tickets

1. **Open Ticket**
   - Click ticket to manage

2. **Delete Option**
   - Find "Delete Ticket" button
   - (Red button at bottom)

3. **Confirm Deletion**
   - Dialog: "Are you sure you want to delete ticket #XXX?"
   - Click "Yes" to confirm
   - Ticket permanently deleted

4. **Result**
   - Ticket removed from system
   - No longer appears in lists
   - History deleted

⚠️ **WARNING**: Deletion is permanent and cannot be undone

---

#### Step 6: Ticket History & Audit Trail

1. **View History**
   - Open any ticket
   - Scroll to "History" section
   - See chronological log of all changes

2. **History Entry Details**
   Each entry shows:
   - **Type**: "Status Change" or "Comment"
   - **Content**: What changed or comment text
   - **Date & Time**: When change occurred
   - **Updated By**: Admin or user name
   - **Role**: Was it admin or user action

**Sample History:**
```
2024-01-20 10:30 AM - Admin "support_team" (Admin)
Status: Open → In Progress
"Investigating the reported issue"

2024-01-20 11:15 AM - Admin "support_team" (Admin)
Comment: "Found root cause in database query"

2024-01-20 02:00 PM - Admin "support_team" (Admin)
Status: In Progress → Closed
Comment: "Fixed and deployed to production"

2024-01-20 02:05 PM - User "john_doe" (User)
Comment: "Thanks! Confirmed working now"
```

---

#### Step 7: Advanced Admin Functions

**Search & Filter:**
- Use search bar for specific tickets
- Filter by status, priority, user
- Real-time results

**Bulk Operations** (Future):
- Mass assign tickets
- Bulk status changes
- Export reports (CSV/PDF)

---

## ✨ Features Overview

### 🔐 All Users
| Feature | Description |
|---------|-------------|
| Secure Authentication | JWT token-based login system |
| Create/View Tickets | Full ticket lifecycle management |
| Comments | Add messages to communicate |
| Real-time Search | Find tickets instantly |
| Status Tracking | Monitor ticket progress |
| History View | Complete audit trail |
| Modern UI | Beautiful glassmorphism design |
| Loading States | Visual feedback during operations |

### 📝 User-Only Features
| Feature | Description |
|---------|-------------|
| Create Tickets | Submit support requests |
| View Own Tickets | See only your tickets |
| Track Status | Monitor progress |
| Add Comments | Communicate with admins |
| View History | See ticket timeline |

### 🎯 Admin-Only Features
| Feature | Description |
|---------|-------------|
| Dashboard Stats | Overview of all tickets |
| Manage All Tickets | Access every ticket |
| Assign Tickets | Assign to self/other admins |
| Change Status | Update ticket status |
| Delete Tickets | Remove from system |
| User Management | Promote users to admin |
| Audit Trail | Complete change history |

---

## 🎯 Common Workflows

### User Workflow: Report Issue

```
1. Launch App
2. New user?
   └─ Click "Create Account"
   └─ Enter username & password
3. Login
   └─ Username: your_username
   └─ Password: your_password
4. Dashboard appears
5. Click "Create New Ticket"
6. Enter details:
   └─ Subject: Issue title
   └─ Description: Full details
   └─ Priority: Select level
7. Click "Create Ticket"
8. Ticket appears in list with number
9. Wait for admin response
10. Check ticket for updates
11. Add comments as needed
12. Ticket closed when resolved
```

### Admin Workflow: Resolve Issue

```
1. Admin Login
   └─ Username: admin
   └─ Password: Admin@123
2. View dashboard
   └─ See all tickets
   └─ Review statistics
3. Find ticket to work on
   └─ Click in list
4. Ticket Details window
   └─ View full information
5. Assign to self
   └─ Select from dropdown
6. Change status
   └─ Set to "In Progress"
7. Add comment
   └─ Explain actions
8. Click "Save Changes"
9. Work on issue (external tools)
10. Update status
    └─ Change to "Closed"
11. Add resolution comment
12. Save changes
13. User sees closed ticket + solution
```

### Admin Workflow: Promote User

```
1. Admin login
2. Dashboard
3. Click "Manage Users"
4. User Management window opens
5. Find user to promote
6. Click "Promote to Admin"
7. Confirm in dialog
8. User now has admin access
9. User can manage tickets & other users
```

---

## 🏗️ Architecture

### MVVM Pattern

```
CustomerSupportWPF/
├── Models/              # Data models
├── ViewModels/          # Business logic
├── Views/               # XAML UI
├── Services/            # API & business services
├── Converters/          # Data converters
├── Styles/              # XAML styling
└── App.xaml.cs          # Dependency injection
```

### Key Services

- **ApiService**: HTTP communication with backend
- **AuthService**: Authentication & authorization
- **TicketService**: Ticket operations
- **NavigationService**: Window management

---

## 🎨 UI Design - Liquid Glass Theme

Modern glassmorphism design featuring:

- **Semi-transparent panels** with blur effects
- **Smooth animations** and transitions
- **Rounded corners** (8-16px radius)
- **Color Palette**:
  - Primary: Indigo (#6366F1)
  - Success: Green (#22C55E)
  - Warning: Amber (#FBBF24)
  - Error: Red (#EF4444)
  - Background: Dark Blue (#0F172A)
  - Surface: Slate (#1E293B)
- **Clean typography** with proper hierarchy
- **Soft shadows** for depth
- **Loading indicators** with emoji

---

## 🔒 Security

- 🔐 **JWT Authentication**: Secure token-based system
- 🔑 **In-Memory Storage**: Tokens stored safely in memory
- 🛡️ **Automatic Token Injection**: Added to all API calls
- 🚪 **401 Handling**: Auto logout on unauthorized access
- 👤 **Role-Based Access**: Enforced at UI and API level

### Security Best Practices

- ✅ Change default admin password immediately
- ✅ Use strong passwords (upper + lower + numbers + special chars)
- ✅ Never share admin credentials
- ✅ Log out after use
- ✅ Keep application updated

---

## 🐛 Troubleshooting

### Cannot Connect to API

**Error**: "Network error. Please check your connection..."

**Solutions**:
1. Verify API running: `http://localhost:7084`
2. Check firewall settings
3. Test API in browser
4. Verify ApiService.cs configuration

### Cannot Create Account

**Error**: "Registration failed"

**Solutions**:
1. Password must be 6+ characters
2. Username must be unique
3. Ensure API is running
4. Check error message details

### Cannot Login

**Error**: "Invalid username or password"

**Solutions**:
1. Check username spelling
2. Verify password (case-sensitive)
3. Ensure account exists
4. Try default: `admin` / `Admin@123`

### Tickets Not Showing

**Issue**: Empty ticket list

**Solutions**:
1. Create a test ticket
2. Click Refresh button
3. Check API connection
4. Verify user is logged in

### Text Not Visible in TextBoxes

**Issue**: Cannot see typed text

**Solution**:
- Text is there but styling issue
- Clear field and retype
- Restart application

### Loading Indicator Stuck

**Issue**: "⏳ Loading..." never completes

**Solutions**:
1. Check internet connection
2. Verify API is responding
3. Wait 30 seconds for timeout
4. Check API logs
5. Restart application

---

## 📦 Dependencies

- `Microsoft.Extensions.DependencyInjection` - DI container
- `Microsoft.Extensions.Http` - HTTP client factory
- `Newtonsoft.Json` - JSON handling
- `.NET 8.0` - Framework

---

## 🔧 Configuration

### API Endpoint
In `Services/ApiService.cs`:
```csharp
_httpClient.BaseAddress = new Uri("http://localhost:7084/api/");
```

### Dependency Injection
In `App.xaml.cs`:
```csharp
services.AddHttpClient<ApiService>();
services.AddSingleton<AuthService>();
services.AddSingleton<TicketService>();
services.AddSingleton<NavigationService>();
```

---

## ❓ FAQ

**Q: Can users see other users' tickets?**
A: No. Users only see their own tickets. Admins see all tickets.

**Q: What if I delete a ticket?**
A: Permanent deletion. Ticket and history removed from system.

**Q: How long do sessions last?**
A: Until logout or JWT token expiration.

**Q: Can users edit tickets?**
A: No. Only admins can edit. Users can add comments.

**Q: Maximum password length?**
A: No limit. Longer is more secure.

**Q: Can I downgrade an admin?**
A: No. Only admins manage admin accounts.

**Q: Is there a mobile app?**
A: Not yet. Desktop WPF only. Mobile planned.

**Q: Can I change my username?**
A: Not currently. Create new account if needed.

**Q: What is the max ticket subject length?**
A: No hard limit, but keep reasonable (< 500 chars recommended).

**Q: Can admins create tickets for users?**
A: Yes, via "Create New Ticket" button.

---

## 🚀 Future Enhancements

- [ ] Real-time notifications (SignalR)
- [ ] File attachments
- [ ] Advanced filtering
- [ ] PDF/Excel export
- [ ] Dark/Light theme toggle
- [ ] Offline mode
- [ ] Multi-language support
- [ ] Email notifications
- [ ] Ticket templates
- [ ] SLA tracking
- [ ] Mobile app

---

## 📄 License

Technical assignment project.

---

## 👨‍💻 Built With

- WPF for UI
- .NET 8.0 Framework
- MVVM Architecture
- Modern glassmorphism design
- JWT Authentication

---

**Last Updated**: January 2024  
**Version**: 1.0.0  
**Framework**: .NET 8.0  
**Status**: Production Ready
