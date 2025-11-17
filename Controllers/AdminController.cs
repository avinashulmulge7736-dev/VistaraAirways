using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VistaraAirways.Models;

namespace VistaraAirways.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string userType)
        {


            {
                if (userType == "admin")
                {
                    // Redirect to Admin action
                    return RedirectToAction("Admin");
                }
                else if (userType == "emp")
                {
                    // Redirect to Emp action
                    return RedirectToAction("Emp");
                }

                // Default case (optional)
                return RedirectToAction("Index");
            }
        }
        public ActionResult Admin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Admin(AdminModel obj)
        {
            if (ModelState.IsValid)
            {
                AdminRepository a = new AdminRepository();
                if (a.AdminCheck(obj.Username, obj.Password))
                {
                    return View("Adminhome", obj);
                }
                else
                {
                    ViewBag.Msg = "invalid username or password";

                    return View();
                }
            }
            else
            {
                return View();
            }
        }
        public ActionResult Emp()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Emp(AdminModel obj)
        {
            if (ModelState.IsValid)
            {
                AdminRepository a = new AdminRepository();
                if (a.EmpCheck(obj.Username, obj.Password))
                {
                    return View("Emphome", obj);
                }
                else
                {
                    ViewBag.Msg = "invalid username or password";

                    return View();
                }
            }
            else
            {
                return View();
            }
        }
        public ActionResult Adminhome()
        {
            return View();
        }
        public ActionResult Adminmenu()
        {
            return View();
        }
        public ActionResult Emphome()
        {
            return View();
        }
        public ActionResult Empmenu()
        {
            return View();
        }
        public ActionResult ehome()
        {
            flightdetailsrepository obj = new flightdetailsrepository();
            ModelState.Clear();
            return View(obj.GetAllFlights());
        }
        public ActionResult Projectinterface()
        {
            return View();  
        }
        public ActionResult aboutus()
        {
            return View();
        }
        public ActionResult contactus()
        {
            return View();
        }
        public ActionResult emploin()
        {
            return View();  
        }
        [HttpPost]
        public ActionResult emploin(empmodel obj)
        {
            if (ModelState.IsValid)
            {
                AdminRepository obj1 = new AdminRepository();
                obj1.addemp(obj);
                return RedirectToAction("Login");   
            }
            return View();  
        }
        public ActionResult FlightManagement()
        {
            return View();

        }
        public ActionResult FlightLogs()
        {
            return View();

        }
        public ActionResult CrewManagement()
        {
            return View();

        }




    }
}