# Todo App - .NET Blazor Implementation

## Overview
This is a Todo application built using .NET 8 Blazor Server. Since .NET MAUI workloads were not available in the development environment, this implementation uses Blazor to provide a cross-platform Todo application that can run on any device with a web browser.

## Features Implemented
✅ **Add Todo**: Users can create new todo items with title and description  
✅ **View Todo List**: Display all todos in a responsive card layout  
✅ **Mark as Complete**: Toggle completion status with checkboxes  
✅ **Delete Todo**: Remove todos from the list  
✅ **Edit Todo**: Modify existing todo items  
✅ **Filtering**: Filter todos by All, Pending, or Completed status  
✅ **Statistics**: Show total and completed task counts  
✅ **Responsive UI**: Bootstrap-based responsive design  
✅ **Data Persistence**: In-memory storage with sample data (persists during session)  

## Technology Stack
- **.NET 8.0**: Target framework
- **Blazor Server**: For reactive UI with server-side rendering
- **Bootstrap 5**: For responsive styling and components
- **C#**: Programming language
- **MVVM Pattern**: Implemented through Blazor components and services
- **Dependency Injection**: Service registration and injection
- **Data Binding**: Two-way binding between UI and data models

## Project Structure
```
TodoApp/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor        # Main layout template
│   │   └── NavMenu.razor           # Navigation menu
│   └── Pages/
│       ├── Home.razor              # Main todo list page
│       ├── AddTodo.razor           # Add new todo page
│       └── EditTodo.razor          # Edit existing todo page
├── Models/
│   └── TodoItem.cs                 # Todo data model
├── Services/
│   ├── ITodoService.cs             # Service interface
│   └── TodoService.cs              # Service implementation
└── Program.cs                      # Application startup
```

## Running the Application

### Prerequisites
- .NET 8.0 SDK or later
- Any modern web browser

### Build and Run
1. Navigate to the TodoApp directory:
   ```bash
   cd TodoApp
   ```

2. Build the application:
   ```bash
   dotnet build
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

4. Open your browser and navigate to the URL shown in the console (typically `http://localhost:5284`)

### Running the Complete Solution
To run the entire solution including the Blog API:
```bash
# From the root directory
dotnet build
cd TodoApp
dotnet run
```

## Usage Instructions

### Adding a Todo
1. Click the "Add Todo" button on the main page or use the navigation menu
2. Fill in the title (required) and description (optional)
3. Optionally mark it as completed immediately
4. Click "Save Todo" to add it to the list

### Managing Todos
- **Mark Complete**: Check/uncheck the checkbox next to any todo
- **Edit**: Click the "Edit" button on any todo card
- **Delete**: Click the "Delete" button on any todo card
- **Filter**: Use the "All", "Pending", or "Completed" buttons to filter the view

### Data Persistence
The current implementation uses in-memory storage with sample data. In a production MAUI application, this would be replaced with:
- Local database (SQLite)
- Platform-specific secure storage
- Cloud synchronization

## Sample Data
The application includes three sample todos:
1. "Learn .NET MAUI" (pending)
2. "Build Todo App" (pending)  
3. "Setup Development Environment" (completed)

## Cross-Platform Considerations
While this Blazor implementation runs in web browsers, the code structure and patterns used (MVVM, dependency injection, data binding) are directly applicable to .NET MAUI applications. The main differences would be:
- XAML views instead of Razor pages
- Platform-specific storage instead of in-memory storage
- Native platform APIs instead of web APIs

## Future Enhancements
- Persistent local storage using IndexedDB
- Offline support with progressive web app features
- Due dates and reminders
- Categories and tags
- Search functionality
- Export/import capabilities
- Dark mode theme support

## Architecture Highlights
- **MVVM Pattern**: Clear separation between UI (Views), business logic (Services), and data (Models)
- **Dependency Injection**: Proper service registration and injection for testability
- **Component-Based**: Reusable Blazor components with proper data binding
- **Responsive Design**: Mobile-first Bootstrap layout
- **Type Safety**: Strong typing throughout with validation attributes
- **Navigation**: Proper routing and navigation between pages

This implementation demonstrates all the core concepts and patterns that would be used in a .NET MAUI application, making it an excellent foundation for cross-platform mobile development.