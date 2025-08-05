using MYtodo.Models;

namespace MYtodo.Repos
{
    public interface ITodoRepos
    {
        List<TodoItem> GetAll();
        TodoItem? GetById(int id);
        void Add(TodoItem item);
        void Update(TodoItem item); 
        void Delete(int id);

    }
}
