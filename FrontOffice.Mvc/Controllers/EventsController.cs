using FrontOffice.Mvc.Models;
using FrontOffice.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace FrontOffice.Mvc.Controllers
{
    [Route("events")]
    public class EventsController : Controller
    {
        private readonly EventApiService _service;

        public EventsController(EventApiService service)
        {
            _service = service;
        }


        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var events = await _service.GetAll();
            return View(events);
        }


        [HttpGet("{id:int}/reservations")]
        public async Task<IActionResult> Reservation(int id)
        {
            try
            {
                var evenement = await _service.GetEventById(id);

                var reservations = await _service.GetReservation(id);

                ViewBag.EventId = id;
                ViewBag.PlaceDisponible = evenement?.PlaceDisponible ?? 0;
                ViewBag.EventTitre = evenement?.Titre ?? "Événement";
                ViewBag.TotalPlaces = evenement?.Place ?? 0;

                return View(reservations);
            }
            catch (Exception ex)
            {
                ViewBag.EventId = id;
                ViewBag.PlaceDisponible = 0;
                ViewBag.EventTitre = "Événement non trouvé";
                ViewBag.TotalPlaces = 0;

                return View(new List<ReservationDto>());
            }
        }


        [HttpGet("{id:int}/reservations/create")]
        public async Task<IActionResult> CreateReservation(int id)
        {
            var evenement = await _service.GetEventById(id);

            ViewBag.PlaceDisponible = evenement?.PlaceDisponible ?? 0;

            return View(new ReservationCreateDto { EventId = id });
        }


        [HttpPost("{id:int}/reservations/create")]
        public async Task<IActionResult> CreateReservation(int id, ReservationCreateDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.EventId = id;

            var success = await _service.CreateReservation(model);

            if (!success)
            {
                ModelState.AddModelError("", "Erreur lors de l’enregistrement");
                return View(model);
            }

            return RedirectToAction("Reservation", new { id });
        }
    }
}