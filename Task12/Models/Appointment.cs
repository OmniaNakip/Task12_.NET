using System.ComponentModel.DataAnnotations;

namespace Task12.Models
{
    public class Appointment
    {
        public int Id { get; set; }


        [Required]
        public string PatientName { get; set; }


        public DateTime Date { get; set; }


        public string Time { get; set; }


        public int DoctorId { get; set; }


        public Doctor Doctor { get; set; }
    }
}
