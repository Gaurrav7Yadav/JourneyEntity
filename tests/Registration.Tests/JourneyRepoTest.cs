using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Registration.Application.DTOs;
using Registration.Application.Repositories;
using Registration.Domain.Entities;
using Registration.Persistence.DbContext;

namespace Registration.Tests.Repositories
{
    public class JourneyRepoTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task AddJourneyAsync_ShouldAddJourney()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repo = new JourneyRepo(context);

            var journeyDto = new JourneyDTO
            {
                JourneyId = 1,
                JourneyName = "European Adventure",
                JourneyDescription = "A wonderful journey through Europe visiting multiple countries",
                Destination = "Europe",
                DurationInDays = 14,
                Budget = 5000.00m
            };

            // Act
            var result = await repo.AddJourneyAsync(journeyDto);

            // Assert
            var saved = await context.Journeys.FirstOrDefaultAsync(j => j.JourneyId == 1);
            Assert.NotNull(saved);
            Assert.Equal("European Adventure", saved.JourneyName);
            Assert.Equal("A wonderful journey through Europe visiting multiple countries", saved.JourneyDescription);
            Assert.Equal("Europe", saved.Destination);
            Assert.Equal(14, saved.DurationInDays);
            Assert.Equal(5000.00m, saved.Budget);
        }

        [Fact]
        public async Task GetAllJourneysAsync_ShouldReturnAllJourneys()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            context.Journeys.AddRange(
                new Journey 
                { 
                    JourneyId = 1, 
                    JourneyName = "Beach Vacation", 
                    JourneyDescription = "Relaxing beach vacation",
                    Destination = "Hawaii",
                    DurationInDays = 7,
                    Budget = 3000.00m
                },
                new Journey 
                { 
                    JourneyId = 2, 
                    JourneyName = "Mountain Trek", 
                    JourneyDescription = "Adventure in the mountains",
                    Destination = "Switzerland",
                    DurationInDays = 10,
                    Budget = 4000.00m
                }
            );
            await context.SaveChangesAsync();

            var repo = new JourneyRepo(context);

            // Act
            var result = await repo.GetAllJourneysAsync();

            // Assert
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetJourneyByIdAsync_ShouldReturnJourney_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            context.Journeys.Add(new Journey 
            { 
                JourneyId = 1, 
                JourneyName = "City Tour", 
                JourneyDescription = "Exploring the city",
                Destination = "Paris",
                DurationInDays = 5,
                Budget = 2500.00m
            });
            await context.SaveChangesAsync();

            var repo = new JourneyRepo(context);

            // Act
            var result = await repo.GetJourneyByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("City Tour", result.JourneyName);
            Assert.Equal("Paris", result.Destination);
        }

        [Fact]
        public async Task GetJourneyByIdAsync_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repo = new JourneyRepo(context);

            // Act
            var result = await repo.GetJourneyByIdAsync(99);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateJourneyAsync_ShouldUpdateJourney_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            context.Journeys.Add(new Journey 
            { 
                JourneyId = 1, 
                JourneyName = "Old Journey", 
                JourneyDescription = "Old description",
                Destination = "Old Destination",
                DurationInDays = 3,
                Budget = 1000.00m
            });
            await context.SaveChangesAsync();

            var repo = new JourneyRepo(context);

            var updatedDto = new JourneyDTO
            {
                JourneyId = 1,
                JourneyName = "Updated Journey",
                JourneyDescription = "Updated description",
                Destination = "New Destination",
                DurationInDays = 7,
                Budget = 2000.00m
            };

            // Act
            var result = await repo.UpdateJourneyAsync(1, updatedDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Journey", result.JourneyName);
            Assert.Equal("Updated description", result.JourneyDescription);
            Assert.Equal("New Destination", result.Destination);
            Assert.Equal(7, result.DurationInDays);
            Assert.Equal(2000.00m, result.Budget);
        }

        [Fact]
        public async Task UpdateJourneyAsync_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repo = new JourneyRepo(context);

            var updatedDto = new JourneyDTO
            {
                JourneyId = 99,
                JourneyName = "Non-existent Journey",
                JourneyDescription = "This journey doesn't exist",
                Destination = "Unknown",
                DurationInDays = 1,
                Budget = 100.00m
            };

            // Act
            var result = await repo.UpdateJourneyAsync(99, updatedDto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteJourneyAsync_ShouldDeleteJourney_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            context.Journeys.Add(new Journey 
            { 
                JourneyId = 1, 
                JourneyName = "Journey to Delete", 
                JourneyDescription = "This journey will be deleted",
                Destination = "Delete Land",
                DurationInDays = 1,
                Budget = 100.00m
            });
            await context.SaveChangesAsync();

            var repo = new JourneyRepo(context);

            // Act
            var result = await repo.DeleteJourneyAsync(1);

            // Assert
            Assert.True(result);
            Assert.False(await context.Journeys.AnyAsync(j => j.JourneyId == 1));
        }

        [Fact]
        public async Task DeleteJourneyAsync_ShouldReturnFalse_WhenNotExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repo = new JourneyRepo(context);

            // Act
            var result = await repo.DeleteJourneyAsync(99);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task AddJourneyAsync_ShouldHandleMultipleJourneys()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repo = new JourneyRepo(context);

            var journeyDto1 = new JourneyDTO
            {
                JourneyId = 1,
                JourneyName = "First Journey",
                JourneyDescription = "First journey description",
                Destination = "Destination 1",
                DurationInDays = 5,
                Budget = 1500.00m
            };

            var journeyDto2 = new JourneyDTO
            {
                JourneyId = 2,
                JourneyName = "Second Journey",
                JourneyDescription = "Second journey description",
                Destination = "Destination 2",
                DurationInDays = 10,
                Budget = 3000.00m
            };

            // Act
            var result1 = await repo.AddJourneyAsync(journeyDto1);
            var result2 = await repo.AddJourneyAsync(journeyDto2);

            // Assert
            var allJourneys = await context.Journeys.ToListAsync();
            Assert.Equal(2, allJourneys.Count);
            Assert.Contains(allJourneys, j => j.JourneyId == 1 && j.JourneyName == "First Journey");
            Assert.Contains(allJourneys, j => j.JourneyId == 2 && j.JourneyName == "Second Journey");
        }
    }
} 