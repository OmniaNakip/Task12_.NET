using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Task12.Data
{
    public class HospitalContextFactory
        : IDesignTimeDbContextFactory<HospitalContext>
    {

        public HospitalContext CreateDbContext(string[] args)
        {

            var optionsBuilder =
                new DbContextOptionsBuilder<HospitalContext>();


            optionsBuilder.UseSqlServer(
                "Server=.;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True"
            );


            return new HospitalContext(optionsBuilder.Options);
        }
    }
}