# Application 5 Documentation

# Authentication State Management Application using Blazor

---

# Introduction

The **Authentication State Management Application** is a Blazor application developed using ASP.NET Core Blazor.

This application demonstrates how to implement **state management** in Blazor using a custom service.

The project allows users to:

- Log In
- Log Out
- Share authentication state across multiple components
- Dynamically update the user interface based on authentication status

This application demonstrates real-world concepts used in modern web applications such as:

- State Management
- Dependency Injection
- Shared Services
- Authentication Logic
- Component Communication
- Conditional Rendering

---

# Problem Statement

Create a State Management Service for User Authentication.

The application should:

- Maintain authentication state globally
- Allow user login and logout
- Share authentication data across multiple Blazor components
- Dynamically update UI based on authentication state

---

# Objectives

The objectives of this application are:

- To understand Blazor state management
- To implement a shared service
- To understand dependency injection
- To share data across components
- To dynamically render UI
- To implement authentication state handling

---

# Technologies Used

| Technology | Purpose |
|---|---|
| ASP.NET Core Blazor | Web Framework |
| Razor Components | UI Development |
| C# | Backend Logic |
| Dependency Injection | Service Injection |
| Singleton Service | Shared State Management |
| HTML/CSS | Frontend Design |

---

# Components and Services Used

| Folder | File Name | Purpose |
|---|---|---|
| Pages | Login.razor | Login and Logout UI |
| Services | AuthenticationStateService.cs | Authentication State Management |
| Pages | UserProfile.razor | Displays user profile state |

---

# Authentication State Service

# Complete Code

```csharp
namespace AuthStateApp.Services
{
    public class AuthenticationStateService
    {
        public bool IsAuthenticated { get; private set; }
        public string UserName { get; private set; } = "";

        public event Action? OnChange;

        public void LogIn(string userName = "Student User")
        {
            IsAuthenticated = true;
            UserName = userName;
            NotifyStateChanged();
        }

        public void LogOut()
        {
            IsAuthenticated = false;
            UserName = "";
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
```

---

# Service Explanation

## Purpose

This service acts as the **central authentication state manager** for the entire application.

---

## Responsibilities

- Stores login state
- Stores current username
- Updates authentication status
- Notifies UI components when state changes

---

# Variables Used

| Variable | Type | Purpose |
|---|---|---|
| IsAuthenticated | bool | Stores login status |
| UserName | string | Stores logged-in username |
| OnChange | event | Notifies UI when state changes |

---

# Login Method

## Code

```csharp
public void LogIn(string userName = "Student User")
{
    IsAuthenticated = true;
    UserName = userName;
    NotifyStateChanged();
}
```

---

## Explanation

### Purpose

Logs in the user and updates authentication state.

### Flow

1. User enters username
2. Login method executes
3. Authentication becomes true
4. Username is stored
5. UI components refresh automatically

---

# Logout Method

## Code

```csharp
public void LogOut()
{
    IsAuthenticated = false;
    UserName = "";
    NotifyStateChanged();
}
```

---

## Explanation

### Purpose

Logs out the user and clears authentication state.

### Flow

1. User clicks logout
2. Authentication resets
3. Username clears
4. UI updates automatically

---

# State Change Notification

## Code

```csharp
private void NotifyStateChanged() => OnChange?.Invoke();
```

---

## Explanation

### Purpose

Notifies all subscribed components that authentication state has changed.

### Importance

Without this notification system, UI components would not refresh automatically.

---

# Login Component

# Complete Code

```razor
@page "/login"
@using AuthStateApp.Services
@inject AuthenticationStateService AuthService
@rendermode InteractiveServer

<div class="auth-wrapper">

    <div class="auth-card">

        <h1 class="auth-title">Welcome Back</h1>
        <p class="auth-subtitle">Sign in to continue to your dashboard</p>

        @if (!AuthService.IsAuthenticated)
        {
            <input class="input-box"
                   placeholder="Enter username"
                   @bind="username" />

            <button class="btn primary" @onclick="LoginUser">
                Login In
            </button>
        }
        else
        {
            <div class="success-box">
                You are logged in as <b>@AuthService.UserName</b>
            </div>

            <button class="btn danger" @onclick="LogoutUser">
                Logout
            </button>
        }

        @if (!string.IsNullOrEmpty(message))
        {
            <div class="alert">@message</div>
        }

    </div>

</div>

@code {
    string username = "";
    string message = "";

    void LoginUser()
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            message = "Please enter username!";
            return;
        }

        AuthService.LogIn(username);
        message = "Login successful 🎉";
    }

    void LogoutUser()
    {
        AuthService.LogOut();
        message = "Logged out successfully";
        username = "";
    }
}
```

---

# Login Component Explanation

## Purpose

This component provides the user interface for:

- User Login
- User Logout
- Authentication State Display

---

# Dependency Injection

## Code

```razor
@inject AuthenticationStateService AuthService
```

---

## Explanation

### Purpose

Injects shared authentication service into component.

### Importance

Allows component to access shared authentication state.

---

# Two-Way Binding

## Code

```razor
<input class="input-box"
       placeholder="Enter username"
       @bind="username" />
```

---

## Explanation

### Purpose

Captures username entered by user.

### Concept

Implements two-way binding:

UI ↔ Variable

---

# Conditional Rendering

## Code

```razor
@if (!AuthService.IsAuthenticated)
```

---

## Explanation

### Purpose

Displays different UI depending on authentication status.

### Behavior

| Authentication State | UI Display |
|---|---|
| Not Logged In | Login Form |
| Logged In | Welcome Message + Logout Button |

---

# Login Logic

## Code

```csharp
void LoginUser()
{
    if (string.IsNullOrWhiteSpace(username))
    {
        message = "Please enter username!";
        return;
    }

    AuthService.LogIn(username);
    message = "Login successful 🎉";
}
```

---

## Explanation

### Functionality

- Validates username input
- Calls authentication service
- Updates login state
- Displays success message

---

# Logout Logic

## Code

```csharp
void LogoutUser()
{
    AuthService.LogOut();
    message = "Logged out successfully";
    username = "";
}
```

---

## Explanation

### Functionality

- Calls logout service
- Clears username
- Updates UI
- Displays logout message

---
# UserProfile Component

# Complete Code

```razor
@page "/userprofile"
@using AuthStateApp.Services
@inject AuthenticationStateService AuthService
@rendermode InteractiveServer

<div class="profile-container">

    @if (AuthService.IsAuthenticated)
    {
        <div class="profile-card">

            <h2>Welcome</h2>

            <p>
                Hello, <b>@AuthService.UserName</b>
            </p>

            <p>
                You are successfully logged into the system.
            </p>

        </div>
    }
    else
    {
        <div class="warning-card">

            <h2>User Not Authenticated</h2>

            <p>
                Please login first to access your profile.
            </p>

        </div>
    }

</div>
```

---

# UserProfile Component Explanation

## Purpose

The `UserProfile.razor` component is responsible for displaying user authentication information.

This component checks whether the user is logged in or not using the shared `AuthenticationStateService`.

---

# Component Responsibilities

- Reads authentication state
- Displays logged-in username
- Shows welcome message
- Displays warning when user is not authenticated
- Dynamically updates UI based on login state

---

# Dependency Injection

## Code

```razor
@inject AuthenticationStateService AuthService
```

---

## Explanation

### Purpose

Injects the shared authentication service into the component.

### Importance

Allows the component to:

- Access authentication state
- Access username
- Dynamically update UI

---

# Conditional Rendering

## Code

```razor
@if (AuthService.IsAuthenticated)
```

---

## Explanation

### Purpose

Checks whether the user is authenticated.

### Behavior

| Condition | Result |
|---|---|
| True | Shows user profile |
| False | Shows login warning |

---

# Logged-In User Section

## Code

```razor
<div class="profile-card">

    <h2>Welcome</h2>

    <p>
        Hello, <b>@AuthService.UserName</b>
    </p>

    <p>
        You are successfully logged into the system.
    </p>

</div>
```

---

## Explanation

### Functionality

This section displays:

- Welcome message
- Logged-in username
- Successful authentication message

### Dynamic Data

The username is displayed dynamically using:

```razor
@AuthService.UserName
```

This is an example of **one-way binding** because data flows from backend service → UI.

---

# Non-Authenticated Section

## Code

```razor
<div class="warning-card">

    <h2>User Not Authenticated</h2>

    <p>
        Please login first to access your profile.
    </p>

</div>
```

---

## Explanation

### Functionality

Displays warning message when user is not logged in.

### Purpose

Prevents unauthorized profile access.

---

# Application Flow

## Step 1

Component loads.

---

## Step 2

Authentication service is injected.

---

## Step 3

Component checks:

```csharp
AuthService.IsAuthenticated
```

---

## Step 4

If authenticated:

- Welcome message appears
- Username displays

Otherwise:

- Login warning appears

---

# One-Way Binding Used

## Code

```razor
@AuthService.UserName
```

---

## Explanation

### Purpose

Displays username stored in authentication service.

### Data Flow

Authentication Service → UI

---


# State Management Flow

```text
User Action
   ↓
Login Component
   ↓
AuthenticationStateService
   ↓
State Updated
   ↓
NotifyStateChanged()
   ↓
All Components Re-render
```

---

# Output

# Dashboard page 

<img width="1872" height="891" alt="image" src="https://github.com/user-attachments/assets/461bcb50-1397-4c6e-bcf1-851ac80ec79d" />


---

#  Login Page

<img width="1881" height="883" alt="image" src="https://github.com/user-attachments/assets/8854dd9b-1b1b-41c7-8aa6-ca5dcfde8e27" />


---

# Successful Login

<img width="1866" height="897" alt="image" src="https://github.com/user-attachments/assets/f5aab6fd-2ed2-4e0e-8c1c-22c542abb5fb" />


---

# Successful Logout

<img width="1887" height="892" alt="image" src="https://github.com/user-attachments/assets/b3b988a1-f26f-474c-88d9-d7bdcd9071ed" />



---
# User Profile Status
<img width="1898" height="876" alt="image" src="https://github.com/user-attachments/assets/62f0979a-1cf1-4ad8-87f7-f73314185997" />

---
# Concepts Implemented

| Concept | Description |
|---|---|
| State Management | Shared authentication state |
| Singleton Service | Global state sharing |
| Dependency Injection | Service injection into components |
| Event Notification | UI update triggering |
| Two-Way Binding | Username input binding |
| Conditional Rendering | Dynamic UI display |
| Authentication Logic | Login and logout handling |

---

# Advantages of the Application

- Real-world authentication concept
- Centralized state management
- Clean architecture
- Dynamic UI rendering
- Shared service communication
- Beginner-friendly implementation

---

# Final Architecture

```text
User Interaction
      ↓
Login Component
      ↓
AuthenticationStateService
      ↓
Shared State Updated
      ↓
UI Components Refresh
```

---

# Conclusion

The Authentication State Management Application successfully demonstrates how to manage shared application state in Blazor using a singleton service.

The application implements:

- Login functionality
- Logout functionality
- Shared authentication state
- Dynamic UI updates
- Component communication

This project represents a real-world foundational architecture used in modern web applications for authentication and state management.
