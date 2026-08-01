using System.ComponentModel.DataAnnotations;

namespace Task12.Models
{
    public class Doctor
    {
            public int Id { get; set; }

            [Required]
            public string Name { get; set; }

            public string Specialization { get; set; }

            public string Image { get; set; }


            public List<Appointment> Appointments { get; set; }
    }
}

