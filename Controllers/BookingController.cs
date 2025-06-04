using System.Web.Mvc;
using VistaraAirways.Models;

namespace VistaraAirways.Controllers
{
    public class BookingController : Controller
    {
        private readonly BookingRepository repo = new BookingRepository();

        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.FlightNames = new SelectList(repo.GetAllFlightNames());
            return View();
        }

        [HttpPost]
        public ActionResult Create(string Fname, Booking model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.FlightNames = new SelectList(repo.GetAllFlightNames());
                return View(model);
            }

            int fcode = repo.GetFcodeByFname(Fname);
            model.FCode = fcode;

            repo.InsertBooking(model);

            TempData["Booking"] = model; // Temporarily store the booking
            return RedirectToAction("Ticket");
        }
       
      

        public ActionResult Ticket()
        {
            if (TempData["Booking"] is Booking booking)
            {
                return View(booking);
            }

            // If no booking data is found, redirect back to Create view
            return RedirectToAction("Create");
        }

        public ActionResult BookingSuccess()
        {
            return View();
        }
       

    }
}