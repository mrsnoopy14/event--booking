# Git Day-by-Day Setup Script
# Run from: C:\Users\shekh\Desktop\booking

$ErrorActionPreference = "Continue"

function Log($msg) { Write-Host ">>> $msg" -ForegroundColor Cyan }

Set-Location "C:\Users\shekh\Desktop\booking"

# ---- Check if .git exists already ----
$gitExists = Test-Path ".git"
if (-not $gitExists) {
    Log "Initializing git repo..."
    git init
    git config user.name "mrsnoopy14"
    git config user.email "mrsnoopy14@users.noreply.github.com"
    git remote add origin https://github.com/mrsnoopy14/event--booking.git
}

# ---- MAIN BRANCH: Initial commit ----
Log "Creating main branch with initial commit..."
git checkout -b main 2>$null
if ($LASTEXITCODE -ne 0) { git checkout main }
git add .gitignore EventBookingPortal.slnx
git commit -m "chore: initial repository setup" --allow-empty

# ---- DEVELOP BRANCH ----
Log "Creating develop branch..."
git checkout -b develop 2>$null
if ($LASTEXITCODE -ne 0) { git checkout develop }

# ---- DAY 1: Database Design & Models ----
Log "Feature branch: day-1-database-design..."
git checkout -b feature/day-1-database-design
git add EventBookingPortal.API/Models/
git add EventBookingPortal.API/Data/
git commit -m "feat(day-1): add database models and DbContext

- User, Role, Event, Booking models with proper relationships
- EventBookingDbContext with EF Core configuration
- Unique index on User.Email
- CreatedAt and UpdatedAt timestamps on User and Event"

git checkout develop
git merge --no-ff feature/day-1-database-design -m "Merge branch 'feature/day-1-database-design' into develop"

# ---- DAY 2: Backend Project Setup ----
Log "Feature branch: day-2-backend-setup..."
git checkout -b feature/day-2-backend-setup
git add EventBookingPortal.API/EventBookingPortal.API.csproj
git add EventBookingPortal.API/Properties/
git add EventBookingPortal.API/appsettings.json
git add EventBookingPortal.API/appsettings.Development.json
git commit -m "feat(day-2): backend project setup with layered architecture

- .NET 10 Web API project configured
- NuGet packages: EF Core PostgreSQL, BCrypt, JWT Bearer, Serilog, Swashbuckle
- PostgreSQL connection string in appsettings.json
- JWT configuration (Key, Issuer, Audience)
- Repositories and Services folder structure in place"

git checkout develop
git merge --no-ff feature/day-2-backend-setup -m "Merge branch 'feature/day-2-backend-setup' into develop"

# ---- DAY 3: User Registration ----
Log "Feature branch: day-3-user-registration..."
git checkout -b feature/day-3-user-registration
git add EventBookingPortal.API/Repositories/IUserRepository.cs
git add EventBookingPortal.API/Repositories/UserRepository.cs
git add EventBookingPortal.API/Repositories/IRoleRepository.cs
git add EventBookingPortal.API/Repositories/RoleRepository.cs
git add EventBookingPortal.API/Services/IUserService.cs
git add EventBookingPortal.API/Services/UserService.cs
git add EventBookingPortal.API/Services/IRoleService.cs
git add EventBookingPortal.API/Services/RoleService.cs
git add EventBookingPortal.API/DTOs/RegisterUserDto.cs
git commit -m "feat(day-3): user registration with password hashing

- UserRepository and IRoleRepository with CRUD operations
- UserService with GetUserByEmailAsync and AddUserAsync
- RegisterUserDto with validation (Required, EmailAddress, MinLength)
- BCrypt password hashing on registration
- Unique email constraint enforced at DB and API level"

git checkout develop
git merge --no-ff feature/day-3-user-registration -m "Merge branch 'feature/day-3-user-registration' into develop"

# ---- DAY 4: Login & JWT Authentication ----
Log "Feature branch: day-4-auth-jwt..."
git checkout -b feature/day-4-auth-jwt
git add EventBookingPortal.API/Services/IJwtService.cs
git add EventBookingPortal.API/Services/JwtService.cs
git add EventBookingPortal.API/DTOs/LoginUserDto.cs
git add EventBookingPortal.API/Controllers/AuthController.cs
git add EventBookingPortal.API/Controllers/RoleController.cs
git add EventBookingPortal.API/Controllers/UserController.cs
git add EventBookingPortal.API/Program.cs
git add EventBookingPortal.API/Middleware/
git commit -m "feat(day-4): JWT authentication and role-based authorization

- JwtService generates token with userId, email, role claims
- POST /api/auth/login validates credentials and returns JWT
- Role-based authorization middleware configured (Admin/User)
- Global exception handling middleware with Serilog logging
- Swagger UI with JWT Bearer security definition
- CORS policy for React dev server (localhost:5173)"

git checkout develop
git merge --no-ff feature/day-4-auth-jwt -m "Merge branch 'feature/day-4-auth-jwt' into develop"

# ---- DAY 5: Event Management APIs ----
Log "Feature branch: day-5-event-apis..."
git checkout -b feature/day-5-event-apis
git add EventBookingPortal.API/Repositories/IEventRepository.cs
git add EventBookingPortal.API/Repositories/EventRepository.cs
git add EventBookingPortal.API/Services/IEventService.cs
git add EventBookingPortal.API/Services/EventService.cs
git add EventBookingPortal.API/Controllers/EventController.cs
git add EventBookingPortal.API/DTOs/CreateEventDto.cs
git add EventBookingPortal.API/DTOs/UpdateEventDto.cs
git add EventBookingPortal.API/DTOs/EventResponseDto.cs
git add EventBookingPortal.API/DTOs/BookingResponseDto.cs
git add EventBookingPortal.API/DTOs/CreateBookingDto.cs
git commit -m "feat(day-5): event management CRUD APIs

- GET /api/events with pagination and filtering (search, location, date range, price)
- GET /api/events/{id} - public endpoint
- POST /api/events - Admin only, creates event with seat tracking
- PUT /api/events/{id} - Admin only, partial update supported
- DELETE /api/events/{id} - Admin only
- EventResponseDto and CreateEventDto with validation attributes
- LINQ queries with Include() for Creator navigation property"

git checkout develop
git merge --no-ff feature/day-5-event-apis -m "Merge branch 'feature/day-5-event-apis' into develop"

# ---- Push everything ----
Log "Pushing all branches to GitHub..."
git push -u origin main
git push -u origin develop
git push origin feature/day-1-database-design
git push origin feature/day-2-backend-setup
git push origin feature/day-3-user-registration
git push origin feature/day-4-auth-jwt
git push origin feature/day-5-event-apis

Log "Done! All branches pushed to https://github.com/mrsnoopy14/event--booking"
