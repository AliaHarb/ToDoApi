using ToDoApi.Data;

namespace ToDoApi.Interfaces
{
    public interface ITodoService
    {
        public List<TodoItem> GetAll();
        public  TodoItem? GetById(int id);
        Task<TodoItem> Add(TodoItem newItem);

        public  Task Delete(int id);
         

    }
}
