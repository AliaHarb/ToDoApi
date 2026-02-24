using ToDoApi.Data;
using ToDoApi.Interfaces;

namespace ToDoApi.Services
{
    public class TodoService : ITodoService
    {

         static readonly List<TodoItem> _todos = new List<TodoItem>
    {
        new TodoItem { Id = 1, Title = "Learn API", IsComplete = false }
    };
     
        public async Task<TodoItem> Add(TodoItem newItem)
        {

            _todos.Add(newItem);
            return newItem; 
        }

        public async Task Delete(int id)
        {
            var exist = _todos.FirstOrDefault(i => i.Id == id);
            if (exist != null)
            {
                _todos.Remove(exist);
            }
        }

        public List<TodoItem> GetAll()
        {
            return _todos.ToList();
        }

        public TodoItem? GetById(int id)
        {
            var exist = _todos.FirstOrDefault( i => i.Id == id);
            return exist;
        }
    }
}
