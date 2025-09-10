# EventSphere - College Event Management System

## Overview
EventSphere is a comprehensive full-stack web application designed to manage college events, competitions, cultural fests, and academic events. It provides a centralized platform where students, faculty, and administrators can easily access event details, register for events, and receive notifications.

## Features

### 🎯 Core Functionality
- **Event Management**: Create, edit, and manage college events
- **User Registration**: Secure user authentication with role-based access
- **Event Registration**: Students can register for events with capacity management
- **QR Code Check-in**: Attendance tracking using QR codes
- **Real-time Notifications**: Instant updates and reminders
- **Media Gallery**: Upload and view event photos/videos
- **Event Reviews**: Rating and feedback system
- **Digital Certificates**: Generate certificates for participants

### 👥 User Roles
1. **Visitor**: Browse events without registration
2. **Participant**: Register and participate in events
3. **Organizer**: Create and manage events
4. **Admin**: System administration and event approval

### 🚀 Key Features
- **Responsive Design**: Works on desktop and mobile devices
- **Search & Filter**: Find events by category, department, date
- **Calendar Integration**: Add events to personal calendars
- **Social Sharing**: Share events on social media
- **Analytics Dashboard**: Track participation and engagement
- **Waitlist Management**: Automatic waitlist handling
- **Certificate Generation**: Digital certificates with fee management

## Technology Stack

### Backend
- **ASP.NET Core 9.0**: Web framework
- **Entity Framework Core**: ORM for database operations
- **ASP.NET Core Identity**: User authentication and authorization
- **SQL Server**: Database
- **QRCoder**: QR code generation

### Frontend
- **Bootstrap 5**: Responsive UI framework
- **Font Awesome**: Icons
- **jQuery**: JavaScript library
- **Razor Pages**: Server-side rendering

## Getting Started

### Prerequisites
- .NET 9.0 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd library
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Update connection string**
   - Open `appsettings.json`
   - Update the `EventSphereContext` connection string to point to your SQL Server instance

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access the application**
   - Open browser and navigate to `https://localhost:5001`
   - The application will automatically create the database and seed initial data

### Default Accounts

The system comes with pre-configured accounts:

- **Admin**: `admin@eventsphere.com` / `Admin123!`
- **Organizer**: `organizer@eventsphere.com` / `Organizer123!`
- **Student**: `student@eventsphere.com` / `Student123!`

## Project Structure

```
library/
├── Controllers/           # MVC Controllers
│   ├── AccountController.cs
│   ├── EventsController.cs
│   └── HomeController.cs
├── Data/                 # Database context
│   └── libraryContext.cs
├── Models/              # Data models
│   ├── Event.cs
│   ├── User.cs
│   ├── Registration.cs
│   ├── EventReview.cs
│   ├── EventMedia.cs
│   ├── SavedMedia.cs
│   ├── Notification.cs
│   └── SeedData.cs
├── Services/            # Business logic services
│   ├── IEventService.cs
│   ├── EventService.cs
│   ├── IRegistrationService.cs
│   ├── RegistrationService.cs
│   ├── INotificationService.cs
│   ├── NotificationService.cs
│   ├── IQRCodeService.cs
│   └── QRCodeService.cs
├── Views/               # Razor views
│   ├── Home/
│   ├── Events/
│   ├── Account/
│   └── Shared/
└── wwwroot/            # Static files
    ├── css/
    ├── js/
    └── lib/
```

## Usage Guide

### For Students (Participants)
1. **Register**: Create an account with your details
2. **Browse Events**: View upcoming events by category or department
3. **Register for Events**: Click "Register" on events you want to attend
4. **Check-in**: Use QR code for attendance on event day
5. **Download Certificates**: Get digital certificates after attending
6. **Leave Reviews**: Rate and review events you attended

### For Organizers
1. **Login**: Use organizer credentials
2. **Create Events**: Add new events with details, venue, capacity
3. **Manage Registrations**: View and manage participant lists
4. **Track Attendance**: Scan QR codes for check-ins
5. **Upload Media**: Add photos/videos from events
6. **Generate Certificates**: Issue certificates to participants

### For Administrators
1. **Login**: Use admin credentials
2. **Approve Events**: Review and approve pending events
3. **Manage Users**: View user profiles and assign roles
4. **System Analytics**: View participation statistics
5. **Content Moderation**: Review and approve content
6. **Send Announcements**: Broadcast messages to users

## API Endpoints

### Events
- `GET /Events` - List all events
- `GET /Events/Details/{id}` - Event details
- `POST /Events/Register/{id}` - Register for event
- `POST /Events/CancelRegistration/{id}` - Cancel registration

### Account
- `GET /Account/Register` - Registration form
- `POST /Account/Register` - Create account
- `GET /Account/Login` - Login form
- `POST /Account/Login` - Authenticate user
- `POST /Account/Logout` - Sign out

## Database Schema

### Key Tables
- **Events**: Event information and details
- **AspNetUsers**: User accounts (Identity)
- **Registrations**: Event registrations
- **EventReviews**: User reviews and ratings
- **EventMedia**: Photos and videos
- **Notifications**: System notifications

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License.

## Support

For support and questions:
- Email: support@eventsphere.com
- Documentation: [Link to documentation]
- Issues: [GitHub Issues]

## Roadmap

### Upcoming Features
- [ ] Mobile app (React Native)
- [ ] Payment integration
- [ ] Advanced analytics
- [ ] Multi-language support
- [ ] API for third-party integrations
- [ ] Advanced reporting features

---

**EventSphere** - Transforming college event management through technology.
