# GYM Management System

A comprehensive Windows Forms application for managing gym operations, including member management, subscriptions, and payments.

## Overview

This GYM Management System is a desktop application built with C# and Windows Forms (.NET Framework 4.5.2) that provides complete functionality for gym administration and member services.

## Features

### Core Functionality
- **Member Management**: Add, view, update, and delete gym members
- **Authentication**: Secure login system for authorized access
- **Subscription Management**: Handle member subscriptions and plans
- **Payment Processing**: Manage payments and financial transactions
- **User-Friendly Interface**: Intuitive Windows Forms interface with visual elements

### Key Modules
1. **Login System** - Secure authentication for gym staff
2. **Main Dashboard** - Central control panel for navigation
3. **Member Management** - Complete CRUD operations for members
4. **Subscription Handling** - Manage various membership plans
5. **Payment Processing** - Track and process payments
6. **Member Viewing** - Browse and search member information

## Technical Specifications

### Technology Stack
- **Framework**: .NET Framework 4.5.2
- **Language**: C#
- **UI Framework**: Windows Forms
- **IDE**: Visual Studio
- **Project Type**: Windows Executable (WinExe)

### Project Structure
```
GYM/
├── Forms/
│   ├── Login.cs - User authentication
│   ├── MainForm.cs - Main dashboard
│   ├── AddMember.cs - Add new members
│   ├── ViewMembers.cs - View member list
│   ├── UpdateDelete.cs - Update/delete members
│   ├── SubscriptionForm.cs - Manage subscriptions
│   └── Payment.cs - Payment processing
├── Program.cs - Application entry point
├── GYM.csproj - Project configuration
└── Resources/ - Images and assets
```

## Installation & Setup

### Prerequisites
- Windows Operating System
- .NET Framework 4.5.2 or higher
- Visual Studio (recommended for development)

### Running the Application
1. Clone or download the project
2. Open `GYM.sln` in Visual Studio
3. Restore NuGet packages (if any)
4. Build the solution (Build → Build Solution)
5. Run the application (F5 or Start Debugging)

### Alternative: Direct Execution
- Navigate to `bin/Debug/` or `bin/Release/`
- Run `GYM.exe`

## Usage

### Login
1. Launch the application
2. Enter valid credentials on the login screen
3. Access the main dashboard upon successful authentication

### Main Operations
- **Add Members**: Use the Add Member form to register new gym members
- **View Members**: Browse the complete member database
- **Update Information**: Modify existing member details
- **Manage Subscriptions**: Create and manage membership plans
- **Process Payments**: Handle payment transactions and records

## Development Notes

### Key Components
- **Windows Forms**: Each major function has its dedicated form
- **Event-Driven Architecture**: Responsive UI with proper event handling
- **Resource Management**: Images and assets stored in Resources folder
- **Data Binding**: Efficient data presentation and manipulation

### File Organization
- Designer files (`.Designer.cs`) contain auto-generated UI code
- Code-behind files (`.cs`) contain business logic
- Resource files (`.resx`) manage UI resources and images

## System Requirements

### Minimum Requirements
- Windows 7 or later
- .NET Framework 4.5.2
- 2GB RAM
- 100MB available disk space

### Recommended Requirements
- Windows 10 or later
- 4GB RAM or more
- Modern processor for optimal performance

## Contributing

When contributing to this project:
1. Follow existing code patterns and naming conventions
2. Ensure proper error handling in new features
3. Test thoroughly before submitting changes
4. Update documentation for new functionality

## License

This project is proprietary software intended for gym management purposes.

## Support

For technical support or questions about the GYM Management System, please contact the development team.

---

**Version**: 1.0  
**Last Updated**: 2025  
**Framework**: .NET Framework 4.5.2  
**Platform**: Windows Desktop Application
