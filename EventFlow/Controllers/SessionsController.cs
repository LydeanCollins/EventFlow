using Common.Models;
using Common.Interfaces;
using EventFlow.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Components;

namespace Presentation.Controllers
{
    public class SessionsController : Controller
    {
        private readonly IEventRepository _repository;

        public SessionsController(IEventRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index(int eventId)
        {
            var eventItem = _repository.GetEventById(eventId);
            if (eventItem == null)
            {
                return NotFound();
            }

            var sessions = _repository.GetSessions(eventId);
            ViewBag.EventId = eventId;
            return View(sessions);
        }

        [HttpGet]
        public IActionResult Add(int eventId)
        {
            var eventItem = _repository.GetEventById(eventId);
            if (eventItem == null)
            {
                return NotFound();
            }

            var session = new Session();
            session.EventId = eventId;
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Session session)
        {
            if (session == null)
            {
                return BadRequest();
            }

            ModelState.Remove(nameof(Session.Event));

            if (ModelState.IsValid)
            {
                _repository.AddSession(session);
                return RedirectToAction("Index", new { eventId = session.EventId });
            }
            return View(session);
        }
    }
}
