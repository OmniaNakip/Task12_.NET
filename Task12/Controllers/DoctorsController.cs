using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task12.Data;
using Task12.Models;

namespace Task12.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly HospitalContext _context;

        public DoctorsController(HospitalContext context)
        {
            _context = context;
        }

        private const int PageSize = 3;

        // GET: /Doctors
        public IActionResult Index(string? name, string? specialization, int page = 1)
        {
            var doctors = _context.Doctors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                doctors = doctors.Where(d => d.Name.Contains(name));

            if (!string.IsNullOrWhiteSpace(specialization))
                doctors = doctors.Where(d => d.Specialization.Contains(specialization));

            int totalDoctors = doctors.Count();
            int totalPages = (int)Math.Ceiling(totalDoctors / (double)PageSize);
            if (totalPages < 1) totalPages = 1;

            page = Math.Max(1, Math.Min(page, totalPages));

            var pagedDoctors = doctors
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchName = name;
            ViewBag.SearchSpecialization = specialization;

            return View(pagedDoctors);
        }
    }
}