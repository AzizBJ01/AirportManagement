using AM.APPCORE.domain;
using AM.INFRASTRUCTURE.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.INFRASTRUCTURE
{
    public class AMContext : DbContext
    {

        
        //les classes: dbset
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Passenger> Passengers { get; set; }

        public DbSet<Plane> Planes { get; set; }

        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Traveller> Travellers { get; set; }

        //chaine de cnx
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb;
                Initial Catalog=AirportManagementDBarctic;Integrated Security=true");
            base.OnConfiguring(optionsBuilder);
        }

        //les fluent api configurations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new FlightConfiguration());
            modelBuilder.ApplyConfiguration(new PlaneConfiguration());
            //config TPH (descriminator)
            /*modelBuilder.Entity<Passenger>()
                 .HasDiscriminator<int>("PassengerType")
                 .HasValue<Staff>(1)
                 .HasValue<Traveller>(2)
                 .HasValue<Passenger>(0);*/

            //config table par type (tpt) apply 1 only approach tpt OR thp
            modelBuilder.Entity<Staff>()
                .ToTable("Staffs");

            modelBuilder.Entity<Traveller>()
                .ToTable("Travellers");

        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
           /* configurationBuilder.Properties<String>()
                .HaveMaxLength(25); */
           configurationBuilder.Properties<DateTime>()
                .HaveColumnType("date");
        }

    }
}
