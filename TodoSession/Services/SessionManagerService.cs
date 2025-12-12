using System.Collections.Generic;
using System.Text.Json;

namespace TodoSession.Services
{
    public class SessionManagerService:ISessionManager
    {
        public void Add(string key,object list, HttpContext context)
        {
            string chaine = JsonSerializer.Serialize(list);
            context.Session.SetString(key, chaine);
        }

        public T Get<T>(string key,HttpContext context)
        {
            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");
        }
    }
}
