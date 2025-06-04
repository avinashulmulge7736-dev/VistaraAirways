using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VistaraAirways.Models;

namespace VistaraAirways.Controllers
{
    public class AdminCRUDController : Controller
    {

        // GET: Employee
        public ActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Add(Flightdetails obj)
        {

            if (ModelState.IsValid)
            {
                flightdetailsrepository s = new flightdetailsrepository();
                s.AddFlight(obj);
                return RedirectToAction("view");

            }
            return View();
        }

        public ActionResult view()
        {
            flightdetailsrepository obj = new flightdetailsrepository();
            ModelState.Clear();
            return View(obj.GetAllFlights());
        }

        public ActionResult update(int id)
        {
            flightdetailsrepository obj = new flightdetailsrepository();
            return View(obj.GetAllFlights().Find(e => e.FCode == id));
        }
        [HttpPost]
        public ActionResult update(int id, Flightdetails obj)
        {
            if (ModelState.IsValid)
            {
                flightdetailsrepository obj1 = new flightdetailsrepository();
                obj1.UpdateFlight(obj);
                return RedirectToAction("view");
            }
            return View();
        }
        public ActionResult Delete(int id)
        {
            if (ModelState.IsValid)
            {
                flightdetailsrepository obj = new flightdetailsrepository();
                obj.DeleteFlight(id);
                return RedirectToAction("view");
            }
            return View();
        }
        public ActionResult Pview()
        {
            flightdetailsrepository obj = new flightdetailsrepository();
            ModelState.Clear();
            return View(obj.Show());
        }
        public ActionResult Pview11()
        {
            flightdetailsrepository obj = new flightdetailsrepository();
            ModelState.Clear();
            return View(obj.Show());
        }


        public ActionResult Deleteemp(int fcode, string seatNo)
        {
            var repo = new BookingRepository();
            bool success = repo.DeleteBooking(fcode, seatNo);

            if (success)
            {
                TempData["SuccessMessage"] = "Ticket cancelled successfully.";
                return RedirectToAction("Index");
            }
            else
            {
                return HttpNotFound("Booking not found.");
            }
        }

        public ActionResult Index()
        {
            return View();
        }



    }
}
    