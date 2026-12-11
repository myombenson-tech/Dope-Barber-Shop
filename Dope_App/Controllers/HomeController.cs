using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace Dope_App.Controllers
{
    public class HomeController : Controller
    {
        private Dope_dbEntities db = new Dope_dbEntities();
        public ActionResult Index()
        {
            ViewBag.Services = new SelectList(db.Services, "Id", "Service_Name");
            ViewBag.Barbers = new SelectList(db.Barbers, "Id", "Name");
            return View();
        }

        private ActionResult Back(string error)
        {
            TempData["Error"] = error;
            return Redirect(Url.Action("Index") + "#newAppointment");
        }

        [HttpPost]
        public ActionResult BookAppointment(Appointment appointment)
        {
            var service = db.Services.Find(appointment.Service_id);
            if (service == null) return Back("Please choose a service.");

            var opening = new TimeSpan(8, 0, 0);
            var closing = new TimeSpan(20, 0, 0);

            if (appointment.Booking_Time < opening || appointment.Booking_Time > closing)
            {
                ModelState.AddModelError("Booking_Time", "Invalid time. Choose a time between 8:00 am and 8:00 pm.");
                return View(appointment);
            }

            var start = appointment.Booking_Time;
            var end = start.Add(TimeSpan.FromMinutes(service.Duration ?? 45));
            if (appointment.Booking_Date.DayOfWeek == DayOfWeek.Sunday)
                return Back("We are closed on Sundays."); 

            var sameDay = db.Appointments.Include(a => a.Service)
                .Where(a => a.Barber_Id == appointment.Barber_Id
                         && a.Booking_Date == appointment.Booking_Date)
                .ToList();

            bool taken = sameDay.Any(a =>
             start < a.Booking_Time.Add(TimeSpan.FromMinutes(a.Service.Duration ?? 45))
             && end > a.Booking_Time);
            if (taken) return Back("That barber is already booked at that time. Please pick another time.");

            try
            {
                db.Appointments.Add(appointment);
                db.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var msg = string.Join("; ", ex.EntityValidationErrors
                    .SelectMany(e => e.ValidationErrors)
                    .Select(v => v.PropertyName + ": " + v.ErrorMessage));
                return Back(msg);
            }

            TempData["Success"] = "Your has been Booking received! We will contact you shortly.";
            return Redirect(Url.Action("Index") + "#newAppointment");
        }
        //Reviews 
        public ActionResult Review(Review review)
        {
            try
            {
                db.Reviews.Add(review);
                db.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ay)
            {
                var msg = string.Join("; ", ay.EntityValidationErrors
                    .SelectMany(e => e.ValidationErrors)
                    .Select(v => v.PropertyName + ": " + v.ErrorMessage));
                TempData["err"] = "Unable to send your review, try again.";
                return Redirect(Url.Action("Index") + "#review");
            }
            TempData["reviewSuccess"] = "Thank you for your feedback! We will look into it.";
            return Redirect(Url.Action("Index") + "#review");
        }

    }
}