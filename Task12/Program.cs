using Microsoft.EntityFrameworkCore;
using Task12.Data;
using Task12.Models;

namespace Task12
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<HospitalContext>(
                options =>
                    options.UseSqlServer(
                        builder.Configuration.GetConnectionString("DefaultConnection")
                    )
            );

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<HospitalContext>();


                if (!db.Doctors.Any())
                {
                    db.Doctors.AddRange(

new Doctor
{
    Name = "Ahmed Ali",
    Specialization = "Cardiology",
    Image = "doctor1.jpg"
},

new Doctor
{
    Name = "Sara Mohamed",
    Specialization = "Dentist",
    Image = "doctor2.jpg"
},

new Doctor
{
    Name = "Omar Hassan",
    Specialization = "Neurology",
    Image = "doctor3.jpg"
},

new Doctor
{
    Name = "Mohamed Adel",
    Specialization = "Dermatology",
    Image = "doctor4.jpg"
},

new Doctor
{
    Name = "Youssef Ahmed",
    Specialization = "Orthopedics",
    Image = "doctor5.jpg"
},

new Doctor
{
    Name = "Mona Ali",
    Specialization = "Pediatrics",
    Image = "doctor6.jpg"
}

);
                    db.SaveChanges();

                }

            }

            app.Run();
        }
    }
}
