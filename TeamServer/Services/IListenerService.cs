using System.Collections.Generic;
using System.Linq;
using TeamServer.Models.Listeners;

namespace TeamServer.Services
{
    public interface IListenerService
    {
        void AddListener(Listener listener);
        IEnumerable<Listener> GetListerners();
        Listener GetListener(string name);
        void RemoveListener(Listener listener);


    }
    public class ListenerService : IListenerService
    {
        private readonly List<Listener> _listeners = new();
        public void AddListener(Listener listener)
        {
            _listeners.Add(listener);   
        }

        public Listener GetListener(string name)
        {
            return GetListerners().FirstOrDefault(l => l.Name.Equals(name));
        }

        public IEnumerable<Listener> GetListerners()
        {
            return _listeners;
        }

        public void RemoveListener(Listener listener)
        {
            _listeners.Remove(listener);
        }
    }
}
