using Microsoft.EntityFrameworkCore;
using Task12.Models;

namespace Task12.Data
{
   
        public class HospitalContext : DbContext
        {

        public HospitalContext(DbContextOptions<HospitalContext> options)
  : base(options)
        {

        }


        public DbSet<Doctor> Doctors { get; set; }

        public DbSet<Appointment> Appointments { get; set; }



    }
 }

