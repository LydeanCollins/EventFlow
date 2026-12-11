using Common.Models;
using Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Context
{
    public class EventDbRepository : IEventRepository
    {
        public void AddSession(Session session)
        {
            throw new NotImplementedException();
        }

        public void CreateEvent(Event eventItem)
        {
            throw new NotImplementedException();
        }

        public Event? GetEventById(int id)
        {
            throw new NotImplementedException();
        }

        public List<Event> GetEvents()
        {
            throw new NotImplementedException();
        }

        public List<Session> GetSessions(int eventId)
        {
            throw new NotImplementedException();
        }

        private readonly EventDbContext _context;

        public EventDbRepository(EventDbContext context)
        {
            _context = context;
        }
    }
}
