using System.Text.Json;
using TodoApp.Models;

namespace TodoApp.Services
{
    public class TodoService : ITodoService
    {
        private const string StorageKey = "todos";
        private List<TodoItem> _todos = new();
        private int _nextId = 1;

        public TodoService()
        {
            LoadTodos();
        }

        public async Task<List<TodoItem>> GetAllTodosAsync()
        {
            await Task.Delay(1); // Simulate async operation
            return _todos.ToList();
        }

        public async Task<TodoItem?> GetTodoByIdAsync(int id)
        {
            await Task.Delay(1);
            return _todos.FirstOrDefault(t => t.Id == id);
        }

        public async Task<TodoItem> AddTodoAsync(TodoItem todo)
        {
            await Task.Delay(1);
            todo.Id = _nextId++;
            todo.CreatedDate = DateTime.Now;
            _todos.Add(todo);
            await SaveTodosAsync();
            return todo;
        }

        public async Task<TodoItem> UpdateTodoAsync(TodoItem todo)
        {
            await Task.Delay(1);
            var existingTodo = _todos.FirstOrDefault(t => t.Id == todo.Id);
            if (existingTodo != null)
            {
                existingTodo.Title = todo.Title;
                existingTodo.Description = todo.Description;
                existingTodo.IsCompleted = todo.IsCompleted;
                if (todo.IsCompleted && existingTodo.CompletedDate == null)
                {
                    existingTodo.CompletedDate = DateTime.Now;
                }
                else if (!todo.IsCompleted)
                {
                    existingTodo.CompletedDate = null;
                }
                await SaveTodosAsync();
                return existingTodo;
            }
            throw new ArgumentException("Todo not found");
        }

        public async Task<bool> DeleteTodoAsync(int id)
        {
            await Task.Delay(1);
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo != null)
            {
                _todos.Remove(todo);
                await SaveTodosAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> ToggleCompleteAsync(int id)
        {
            await Task.Delay(1);
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo != null)
            {
                todo.IsCompleted = !todo.IsCompleted;
                todo.CompletedDate = todo.IsCompleted ? DateTime.Now : null;
                await SaveTodosAsync();
                return true;
            }
            return false;
        }

        public async Task<List<TodoItem>> GetCompletedTodosAsync()
        {
            await Task.Delay(1);
            return _todos.Where(t => t.IsCompleted).ToList();
        }

        public async Task<List<TodoItem>> GetPendingTodosAsync()
        {
            await Task.Delay(1);
            return _todos.Where(t => !t.IsCompleted).ToList();
        }

        private void LoadTodos()
        {
            // In a real MAUI app, this would use Preferences or secure storage
            // For this Blazor demo, we'll simulate with in-memory storage that persists during session
            try
            {
                // Simulate loading from local storage - in real implementation would use IJSRuntime
                // For now, let's add some sample data
                _todos = new List<TodoItem>
                {
                    new TodoItem { Id = 1, Title = "Learn .NET MAUI", Description = "Study .NET MAUI documentation and examples", IsCompleted = false },
                    new TodoItem { Id = 2, Title = "Build Todo App", Description = "Create a Todo application with CRUD operations", IsCompleted = false },
                    new TodoItem { Id = 3, Title = "Setup Development Environment", Description = "Install Visual Studio and .NET SDK", IsCompleted = true, CompletedDate = DateTime.Now.AddDays(-1) }
                };
                _nextId = _todos.Any() ? _todos.Max(t => t.Id) + 1 : 1;
            }
            catch
            {
                _todos = new List<TodoItem>();
                _nextId = 1;
            }
        }

        private async Task SaveTodosAsync()
        {
            await Task.Delay(1);
            // In a real application, this would save to local storage using IJSRuntime
            // For this demo, the data persists in memory during the session
        }
    }
}