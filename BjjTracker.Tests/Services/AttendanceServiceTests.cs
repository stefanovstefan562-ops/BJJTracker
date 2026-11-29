using BjjTracker.Models;
using BjjTracker.Repositories;
using BjjTracker.Services;
using Moq;
using Xunit;

namespace BjjTracker.Tests.Services
{
    public class AttendanceServiceTests
    {
        [Fact]
        public async Task CreateAsync_AddsAttendanceAndSaves()
        {
            // Arrange
            var attendance = new Attendance { Id = 1 };
            var mockRepository = new Mock<IRepository<Attendance>>();
            var service = new AttendanceService(mockRepository.Object);
            // Act
            await service.CreateAsync(attendance);
            // Assert
            mockRepository.Verify(r => r.AddAsync(attendance), Times.Once);
            mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
        [Fact]
        public async Task ExistsAsync_WhenAttendanceExists_ReturnsTrue()
        {
            // Arrange
            using var context = TestDbContextFactory.Create();
            context.Attendances.Add(new Attendance
            {
                TrainingSession = new TrainingSession { Id = 1, DateOfTheTraining = new DateOnly(2027, 10, 10), Academy = new Academy { Id = 1, AcademyName = "Test Club" } },
                Practitioner = new Practitioner { Id = 1, FirstName = "Stefan", LastName = "Stefanov" }
            });
            await context.SaveChangesAsync();
            var service = new AttendanceService(new Repository<Attendance>(context));
            // Act
            var result = await service.ExistsAsync(1, 1);
            // Assert
            Assert.True(result);
        }
        [Fact]
        public async Task ExistsAsync_WhenAttendanceMissing_ReturnsFalse()
        {
            // Arrange
            using var context = TestDbContextFactory.Create();
            var service = new AttendanceService(new Repository<Attendance>(context));
            // Act
            var result = await service.ExistsAsync(1, 1);
            // Assert
            Assert.False(result);
        }
        [Fact]
        public async Task GetAllAsync_WithoutAcademy_ReturnsAll()
        {
            // Arrange
            using var context = TestDbContextFactory.Create();
            context.Attendances.AddRange(
                new Attendance
                {
                    TrainingSession = new TrainingSession { Id = 1, DateOfTheTraining = new DateOnly(2027, 10, 10), Academy = new Academy { Id = 1, AcademyName = "First Club" } },
                    Practitioner = new Practitioner { Id = 1, FirstName = "Stefan", LastName = "Stefanov" }
                },
                new Attendance
                {
                    TrainingSession = new TrainingSession { Id = 2, DateOfTheTraining = new DateOnly(2027, 10, 11), Academy = new Academy { Id = 2, AcademyName = "Second Club" } },
                    Practitioner = new Practitioner { Id = 2, FirstName = "Georgi", LastName = "Velkov" }
                });
            await context.SaveChangesAsync();
            var service = new AttendanceService(new Repository<Attendance>(context));
            // Act
            var result = await service.GetAllAsync();
            // Assert
            Assert.Equal(2, result.Count);
        }
        [Fact]
        public async Task GetAllAsync_WithAcademyId_ReturnsOnlyThatAcademy()
        {
            // Arrange
            using var context = TestDbContextFactory.Create();
            context.Attendances.AddRange(
                new Attendance
                {
                    TrainingSession = new TrainingSession { Id = 1, DateOfTheTraining = new DateOnly(2027, 10, 10), Academy = new Academy { Id = 1, AcademyName = "First Club" } },
                    Practitioner = new Practitioner { Id = 1, FirstName = "Stefan", LastName = "Stefanov" }
                },
                new Attendance
                {
                    TrainingSession = new TrainingSession { Id = 2, DateOfTheTraining = new DateOnly(2027, 10, 11), Academy = new Academy { Id = 2, AcademyName = "Second Club" } },
                    Practitioner = new Practitioner { Id = 2, FirstName = "Georgi", LastName = "Velkov" }
                });
            await context.SaveChangesAsync();
            var service = new AttendanceService(new Repository<Attendance>(context));
            // Act
            var result = await service.GetAllAsync(1);
            // Assert
            Assert.Single(result);
        }

        [Fact]
        public async Task GetAllByPractitionerAsync_ReturnsOnlyThatPractitioner()
        {
            // Arrange
            using var context = TestDbContextFactory.Create();
            context.Attendances.AddRange(
                new Attendance
                {
                    TrainingSession = new TrainingSession { Id = 1, DateOfTheTraining = new DateOnly(2027, 10, 10), Academy = new Academy { Id = 1, AcademyName = "First Club" } },
                    Practitioner = new Practitioner { Id = 1, FirstName = "Stefan", LastName = "Stefanov" }
                },
                new Attendance
                {
                    TrainingSession = new TrainingSession { Id = 2, DateOfTheTraining = new DateOnly(2027, 10, 11), Academy = new Academy { Id = 2, AcademyName = "Second Club" } },
                    Practitioner = new Practitioner { Id = 2, FirstName = "Georgi", LastName = "Velkov" }
                });
            await context.SaveChangesAsync();
            var service = new AttendanceService(new Repository<Attendance>(context));
            // Act
            var result = await service.GetAllByPractitionerAsync(1);
            // Assert
            Assert.Single(result);
        }
    }
}