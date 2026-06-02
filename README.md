# Tutorial 10 User Panel

## How to run

```bash
dotnet run --project Tutorial10/Tutorial10.csproj
```

Open the local URL printed by `dotnet run`.

## How to create a test user

Open `/Account/Register`, enter an email and a password with at least 8 characters, and submit the form. New registered users receive the `User` role.

## Admin login

The app seeds a local demo admin account on startup if it does not already exist:

- Email: `admin@example.com`
- Password: `Admin123!`

This password is only for local assignment testing. It can be changed with configuration keys `SeedAdmin:Email` and `SeedAdmin:Password`.

## Password hashing

Password hashing is in `Controllers/AccountController.cs` during registration and login verification. The seeded admin password is hashed in `Program.cs`. The app uses `Microsoft.AspNetCore.Identity.PasswordHasher<AppUser>`.

## Authentication configuration

Cookie authentication is configured in `Program.cs` with `AddAuthentication`, `AddCookie`, `UseAuthentication`, and `UseAuthorization`.

## Protected actions

- `DashboardController` is protected with `[Authorize]`.
- `AdminController` is protected with `[Authorize(Roles = "Admin")]`.
- `AccountController.Logout` is protected with `[Authorize]`.

## Storage

Users and notes are stored by `Data/JsonUserRepository.cs` in `App_Data/user-panel.json`. Stored passwords are password hashes, not plain text.

## Questions

Passwords must not be stored as plain text because anyone who reads the storage file or database would immediately know every password.

Raw SHA-256 is not a good password storage choice because it is too fast and makes large offline guessing attacks easier. Password hashing should use a slow, salted password hashing mechanism.

Salt is used so identical passwords do not produce identical hashes and precomputed lookup tables become much less useful.

A salt is stored with the password hash and can be public. A pepper is an additional secret kept outside the database, usually in configuration or secrets storage.

Authentication checks who the user is. Authorization checks what that authenticated user is allowed to do.

Hiding a link in a view is not enough because a user can still request the URL directly. The controller or action must enforce authorization.

A "there is no such user" login message is a problem because it lets attackers discover which emails have accounts. A generic failed login message avoids that leak.
