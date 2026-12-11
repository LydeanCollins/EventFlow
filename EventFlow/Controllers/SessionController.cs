using Common.Models;
using Common.Interfaces;
using EventFlow.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    public class SessionController : Controller
    {
        private readonly IEventRepository _repository;

        public SessionController(IEventRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index(int eventId)
        {
            var sessions = _repository.GetSessions(eventId);
            if (eventId == null)
            {
                return NotFound();
            }
            return View(sessions);
        }

        public IActionResult Add() 
        {
            var session = new Session();
            _repository.AddSession(session);
            return View(session);
        }
    }
}
