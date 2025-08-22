using TodoApp.Models;

namespace TodoApp.Services
{
    public interface ITodoService
    {
        Task<List<TodoItem>> GetAllTodosAsync();
        Task<TodoItem?> GetTodoByIdAsync(int id);
        Task<TodoItem> AddTodoAsync(TodoItem todo);
        Task<TodoItem> UpdateTodoAsync(TodoItem todo);
        Task<bool> DeleteTodoAsync(int id);
        Task<bool> ToggleCompleteAsync(int id);
        Task<List<TodoItem>> GetCompletedTodosAsync();
        Task<List<TodoItem>> GetPendingTodosAsync();
    }
}