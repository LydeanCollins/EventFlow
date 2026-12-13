using Common.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Mvc;
using Presentation.Services.DocumentGeneration;

namespace EventFlow.Controllers
{
    public class EventsController : Controller
    {
        private readonly IEventRepository _repository;
        public EventsController(IEventRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var events = _repository.GetEvents();
            return View(events);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Event());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Event eventItem)
        {
            if (ModelState.IsValid)
            {
                _repository.CreateEvent(eventItem);
                return RedirectToAction("Index");
            }
            return View(eventItem);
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GenerateDocument (int eventId, string documentType, [FromServices] DocumentGenerationService documentService, string? layout = null)
        {
            var eventItem = _repository.GetEventById(eventId);
            if (eventItem == null)
            {
                return NotFound();
            }

            byte[] pdfBytes = documentService.GenerateDocument(
                eventItem, documentType, documentService, layout);

            string fileName = $"{eventItem.Id}-{documentType}.pdf";
            string result = documentService.SaveDocument(pdfBytes, fileName);

            if (result.StartsWith("/documents/"))
            {
                return LocalRedirect(result);
            }
            return File(Convert.FromBase64String(result), "application/pdf", fileName);
        }
    }
}
