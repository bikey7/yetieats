using Microsoft.EntityFrameworkCore;
using restaurantfinalupdated.Models;

namespace restaurantfinalupdated.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Restaurant>()
                .HasOne(r => r.Owner)
                .WithMany(u => u.OwnedRestaurants)
                .HasForeignKey(r => r.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Restaurant)
                .WithMany(r => r.Reviews)
                .HasForeignKey(r => r.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // SEED USERS - 2 Owners, 2 Users, 1 Admin
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "John Owner",
                    Email = "john@example.com",
                    Password = "password123",
                    UserType = "Owner",
                    IsActive = true,
                    RegistrationDate = new DateTime(2024, 1, 1)
                },
                new User
                {
                    Id = 2,
                    Name = "Maria Owner",
                    Email = "maria@example.com",
                    Password = "password123",
                    UserType = "Owner",
                    IsActive = true,
                    RegistrationDate = new DateTime(2024, 1, 2)
                },
                new User
                {
                    Id = 3,
                    Name = "Alex User",
                    Email = "alex@example.com",
                    Password = "password123",
                    UserType = "User",
                    IsActive = true,
                    RegistrationDate = new DateTime(2024, 1, 3)
                },
                new User
                {
                    Id = 4,
                    Name = "Sam User",
                    Email = "sam@example.com",
                    Password = "password123",
                    UserType = "User",
                    IsActive = true,
                    RegistrationDate = new DateTime(2024, 1, 4)
                },
                new User
                {
                    Id = 5,
                    Name = "Admin User",
                    Email = "admin@restaurant.com",
                    Password = "admin123",
                    UserType = "Admin",
                    IsActive = true,
                    RegistrationDate = new DateTime(2024, 1, 5)
                }
            );

            // SEED RESTAURANTS
            modelBuilder.Entity<Restaurant>().HasData(
                new Restaurant
                {
                    Id = 1,
                    Name = "John's Pizza Palace",
                    Description = "Best New York style pizza in town. Family-friendly atmosphere with authentic Italian recipes passed down for generations.",
                    Location = "123 Main St, New York, NY 10001",
                    City = "New York",
                    CuisineType = "Italian",
                    PhoneNumber = "555-0101",
                    OpeningHours = "Mon-Thu 11AM-10PM, Fri-Sat 11AM-11PM, Sun 12PM-9PM",
                    Website = "https://johnspizza.com",
                    ImageUrl = "/images/pizza.jpg",
                    PriceRange = "$$",
                    Rating = 4.5,
                    OwnerId = 1,
                    IsApproved = true,
                    CreatedDate = new DateTime(2024, 1, 10)
                },
                new Restaurant
                {
                    Id = 2,
                    Name = "Maria's Taqueria",
                    Description = "Authentic Mexican street tacos made with fresh ingredients daily. Our family recipes will transport you to Mexico City!",
                    Location = "456 Oak Ave, Los Angeles, CA 90001",
                    City = "Los Angeles",
                    CuisineType = "Mexican",
                    PhoneNumber = "555-0102",
                    OpeningHours = "Daily 10AM-10PM",
                    Website = "https://mariastaqueria.com",
                    ImageUrl = "/images/tacos.jpg",
                    PriceRange = "$",
                    Rating = 4.7,
                    OwnerId = 2,
                    IsApproved = true,
                    CreatedDate = new DateTime(2024, 1, 12)
                },
                new Restaurant
                {
                    Id = 3,
                    Name = "Sushi Master",
                    Description = "Fresh sushi and Japanese cuisine prepared by expert chefs. We import our fish directly from Tokyo.",
                    Location = "789 Pine St, San Francisco, CA 94101",
                    City = "San Francisco",
                    CuisineType = "Japanese",
                    PhoneNumber = "555-0103",
                    OpeningHours = "Tue-Sun 12PM-9:30PM, Closed Mon",
                    Website = "https://sushimaster.com",
                    ImageUrl = "/images/sushi.jpg",
                    PriceRange = "$$$",
                    Rating = 4.2,
                    OwnerId = 1,
                    IsApproved = false, // Pending approval
                    CreatedDate = new DateTime(2024, 2, 1)
                }
            );

            // SEED REVIEWS - ALL HAVE COMMENTS
            modelBuilder.Entity<Review>().HasData(
                new Review
                {
                    Id = 1,
                    RestaurantId = 1,
                    UserId = 3,
                    Rating = 5,
                    Comment = "Absolutely amazing pizza! The crust is perfect and the sauce is delicious. Best Italian food in NYC!",
                    Date = new DateTime(2024, 1, 15)
                },
                new Review
                {
                    Id = 2,
                    RestaurantId = 1,
                    UserId = 4,
                    Rating = 4,
                    Comment = "Great pizza and atmosphere. A bit pricey but worth it for a special occasion.",
                    Date = new DateTime(2024, 1, 18)
                },
                new Review
                {
                    Id = 3,
                    RestaurantId = 2,
                    UserId = 3,
                    Rating = 5,
                    Comment = "Best tacos in LA! The al pastor is incredible and the salsas are authentic. Highly recommended!",
                    Date = new DateTime(2024, 1, 20),
                    OwnerReply = "Thank you Alex! We're so glad you enjoyed our tacos. Hope to see you again soon!",
                    ReplyDate = new DateTime(2024, 1, 21)
                },
                new Review
                {
                    Id = 4,
                    RestaurantId = 2,
                    UserId = 4,
                    Rating = 5,
                    Comment = "The carnitas tacos are to die for! Great service and friendly staff. Will definitely come back.",
                    Date = new DateTime(2024, 1, 22)
                },
                new Review
                {
                    Id = 5,
                    RestaurantId = 3,
                    UserId = 3,
                    Rating = 4,
                    Comment = "Very fresh sushi and beautiful presentation. The wait can be long but it's worth it.",
                    Date = new DateTime(2024, 2, 5)
                }
            );
        }
    }
}