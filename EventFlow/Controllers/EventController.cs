using Common.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventFlow.Controllers
{
    public class EventController : Controller
    {
        private readonly IEventRepository _repository;
        public EventController(IEventRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var events = _repository.GetEvents();
            return View(events);
        }

        public IActionResult Create()
        {
            var Event = new Event();
            _repository.CreateEvent(Event);
            return View(Event);
        }

        public IActionResult GetEventById(int id)
        {
            var eventItem = _repository.GetEventById(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            return View(eventItem);
        }
    }
}
