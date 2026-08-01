using Microsoft.AspNetCore.Mvc;
using Task12.Data;
using Task12.Models;

namespace Task12.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly HospitalContext _context;

        public AppointmentsController(HospitalContext context)
        {
            _context = context;
        }

        // GET: /Appointments/Create?doctorId=6
        public IActionResult Create(int doctorId)
        {
            var doctor = _context.Doctors.Find(doctorId);
            if (doctor == null)
                return NotFound();

            ViewBag.Doctor = doctor;
            return View();
        }

        // POST: /Appointments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int doctorId, string patientName, DateTime date, string time)
        {
            var doctor = _context.Doctors.Find(doctorId);
            if (doctor == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(patientName))
            {
                ModelState.AddModelError("PatientName", "Patient name is required.");
                ViewBag.Doctor = doctor;
                return View();
            }

            var appointment = new Appointment
            {
                DoctorId = doctorId,
                PatientName = patientName,
                Date = date,
                Time = time
            };

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // GET: /Appointments
        public IActionResult Index()
        {
            var appointments = _context.Appointments
                .OrderByDescending(a => a.Date)
                .ToList();

            return View(appointments);
        }
    }
}