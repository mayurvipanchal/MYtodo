using MYtodo.Models;

namespace MYtodo.Repos
{
    public class InMemoryTodoRepos : ITodoRepos
    {
        private readonly List<TodoItem> _todos = new List<TodoItem>();
        private int _nextId = 1;
        public List<TodoItem> GetAll()
        {
            return _todos;
        }
        public void Add(TodoItem item)
        {
            item.Id = ++_nextId;
            _todos.Add(item);

        }
        public void Delete(int id)
        {
            var item = GetById(id);
            if (item != null)
            {
                _todos.Remove(item);
            }

        }

        public void Update(TodoItem item)
        {

            var existing = GetById(item.Id);
            if (existing != null)
            {

                existing.Title = item.Title;
                existing.Description = item.Description;
                existing.IsCompleted = item.IsCompleted;


            }

        }

        public TodoItem? GetById(int id)
        {
            return _todos.FirstOrDefault(todo => todo.Id == id);
        }

       
    }
}
