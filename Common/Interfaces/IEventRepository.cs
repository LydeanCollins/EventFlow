using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Models;

namespace Common.Interfaces
{
    public interface IEventRepository
    {
        void CreateEvent(Event eventItem);

        List<Event> GetEvents();

        Event? GetEventById(int id);

        void AddSession(Session session);

        List<Session> GetSessions(int eventId);
    }
}
