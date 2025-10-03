# TaskRotator API

A .NET 8 Web API for managing users and tasks with automatic task rotation functionality.

## 📋 Overview

TaskRotator is a sophisticated task management system that automatically assigns and rotates tasks between users according to specific business rules. The system ensures fair distribution of work and tracks task assignments across all users.

## 🚀 Features

### Business Rules
- Users can have a maximum of 3 tasks assigned simultaneously
- Tasks cannot be assigned to the currently assigned user during rotation
- Tasks cannot be assigned to the user from the previous rotation round
- Tasks can be assigned to users from 2+ rounds ago
- When no users are available, tasks remain in "Waiting" state
- Tasks must be assigned to ALL users at least once before completion

### Task States
- **Waiting**: Task created but no available users
- **InProgress**: Task assigned to a user
- **Completed**: Task has been assigned to all existing users

## 🛠️ Getting Started

### Prerequisites
- .NET 8.0 SDK
- Any IDE (Visual Studio, VS Code, Rider)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd TaskRotator
   ```

2. **Build the project**
   ```bash
   dotnet build
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Access the API**
   - Base URL: `http://localhost:5169`
   - Swagger UI: `http://localhost:5169/swagger`

## 📚 API Endpoints

### User Management

#### Get All Users
```http
GET /users
```
**Response**: List of all users with their assigned task IDs

#### Create User
```http
POST /users
Content-Type: application/json

{
    "name": "John"
}
```
**Response**: Created user object

#### Delete User
```http
DELETE /users/{name}
```
**Response**: 204 No Content (also unassigns all user's tasks)

### Task Management

#### Get All Tasks
```http
GET /tasks
```
**Response**: List of all tasks with assignment details

#### Create Task
```http
POST /tasks
Content-Type: application/json

{
    "title": "Implement Feature X"
}
```
**Response**: Created task object (automatically assigned if users available)

#### Complete Task
```http
PUT /tasks/{taskId}/complete
```
**Response**: 200 OK (marks task as completed)

### Task Rotation

#### Manual Task Rotation
```http
POST /tasks/rotate
```
**Response**: Rotation result with statistics

#### Get Rotation Status
```http
GET /tasks/rotation-status
```
**Response**: 
```json
{
    "lastRotationTime": "2025-10-03T10:30:00Z",
    "rotationCount": 42,
    "isHealthy": true
}
```

## 🔧 Development

### Key Design Patterns
- **Dependency Injection**: Constructor injection throughout
- **Repository Pattern**: In-memory collections with thread-safe operations  
- **Service Layer**: Clear separation of business logic
- **Background Services**: Hosted service for automated operations

### Thread Safety
- Uses `ConcurrentDictionary` for thread-safe operations
- Singleton service registration ensures shared state
- Proper scoping in background services
