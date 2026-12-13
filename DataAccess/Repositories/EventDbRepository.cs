using Common.Models;
using Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Context
{
    public class EventDbRepository : IEventRepository
    {

        private readonly EventDbContext _context;

        public EventDbRepository(EventDbContext context)
        {
            _context = context;
        }

        public void AddSession(Session session)
        {
            _context.Sessions.Add(session);
            _context.SaveChanges();
        }

        public void CreateEvent(Event eventItem)
        {
            _context.Events.Add(eventItem);
            _context.SaveChanges();
        }

        public Event? GetEventById(int id)
        {
            return _context.Events.Include(e => e.Sessions).FirstOrDefault(e => e.Id == id);
        }

        public List<Event> GetEvents()
        {
            return _context.Events.ToList();
        }

        public List<Session> GetSessions(int eventId)
        {
            _context.Events.FirstOrDefault(e => e.Id == eventId);
            return _context.Sessions.Where(s => s.EventId == eventId).ToList();
        }
    }
}
