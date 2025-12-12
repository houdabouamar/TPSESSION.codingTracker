using TodoSession.Models;

namespace TodoSession.Services
{
    public interface ISessionManager
    {
        public void Add(string key, object list,HttpContext context);
        public T Get<T>(string key, HttpContext context);

    }
}
