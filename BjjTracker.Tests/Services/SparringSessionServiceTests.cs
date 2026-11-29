using BjjTracker.Models;
using BjjTracker.Models.Enums;
using BjjTracker.Repositories;
using BjjTracker.Services;
using Moq;
using Xunit;

namespace BjjTracker.Tests.Services
{
    public class SparringSessionServiceTests
    {
        [Fact]
        public async Task GetByIdAsync_WhenSparringSessionExists_ReturnsSparringSession()
        {
            // Arrange
            var sparringSession = new SparringSession { Id = 1 };
            var mockRepository = new Mock<IRepository<SparringSession>>();
            mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(sparringSession);
            var service = new SparringSessionService(mockRepository.Object);
            // Act
            var result = await service.GetByIdAsync(1);
            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }
        [Fact]
        public async Task DeleteAsync_WhenSparringSessionExists_DeletesAndSaves()
        {
            // Arrange
            var sparringSession = new SparringSession { Id = 1 };
            var mockRepository = new Mock<IRepository<SparringSession>>();
            mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(sparringSession);
            var service = new SparringSessionService(mockRepository.Object);
            // Act
            await service.DeleteAsync(1);
            // Assert
            mockRepository.Verify(r => r.Delete(sparringSession), Times.Once);
            mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
        [Fact]
        public async Task DeleteAsync_WhenSparringSessionMissing_DoesNothing()
        {
            // Arrange
            var mockRepository = new Mock<IRepository<SparringSession>>();
            mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((SparringSession?)null);
            var service = new SparringSessionService(mockRepository.Object);
            // Act
            await service.DeleteAsync(1);
            // Assert
            mockRepository.Verify(r => r.Delete(It.IsAny<SparringSession>()), Times.Never);
            mockRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
        }
        [Fact]
        public async Task CreateAsync_AddsSparringSessionAndSaves()
        {
            // Arrange
            var sparringSession = new SparringSession { Id = 1 };
            var mockRepository = new Mock<IRepository<SparringSession>>();
            var service = new SparringSessionService(mockRepository.Object);
            // Act
            await service.CreateAsync(sparringSession);
            // Assert
            mockRepository.Verify(r => r.AddAsync(sparringSession), Times.Once);
            mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
        [Fact]
        public async Task UpdateAsync_UpdatesSparringSessionAndSaves()
        {
            // Arrange
            var sparringSession = new SparringSession { Id = 1 };
            var mockRepository = new Mock<IRepository<SparringSession>>();
            var service = new SparringSessionService(mockRepository.Object);
            // Act
            await service.UpdateAsync(sparringSession);
            // Assert
            mockRepository.Verify(r => r.Update(sparringSession), Times.Once);
            mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
        [Fact]
        public async Task GetAllAsync_WithoutPractitioner_ReturnsAll()
        {
            // Arrange
            using var context = TestDbContextFactory.Create();
            context.SparringSessions.AddRange(
                new SparringSession
                {
                    SparringPrtnerName = "Test Partner",
                    SparringResult = SparringResult.Lose,
                    TrainingSession = new TrainingSession { Id = 1, DateOfTheTraining = new DateOnly(2027, 10, 10), Academy = new Academy { Id = 1, AcademyName = "First Club" } },
                    Practitioner = new Practitioner { Id = 1, FirstName = "Stefan", LastName = "Stefanov" }
                },
                new SparringSession
                {
                    SparringPrtnerName = "Test Partner",
                    SparringResult = SparringResult.Win,
                    TrainingSession = new TrainingSession { Id = 2, DateOfTheTraining = new DateOnly(2027, 10, 11), Academy = new Academy { Id = 2, AcademyName = "Second Club" } },
                    Practitioner = new Practitioner { Id = 2, FirstName = "Georgi", LastName = "Velkov" }
                });
            await context.SaveChangesAsync();
            var service = new SparringSessionService(new Repository<SparringSession>(context));
            // Act
            var result = await service.GetAllAsync(null);
            // Assert
            Assert.Equal(2, result.Count);
        }
        [Fact]
        public async Task GetAllAsync_WithPractitionerId_ReturnsOnlyThatPractitioner()
        {
            // Arrange
            using var context = TestDbContextFactory.Create();
            context.SparringSessions.AddRange(
                new SparringSession
                {
                    SparringPrtnerName = "Test Partner",
                    SparringResult = SparringResult.Win,
                    TrainingSession = new TrainingSession { Id = 1, DateOfTheTraining = new DateOnly(2027, 10, 10), Academy = new Academy { Id = 1, AcademyName = "First Club" } },
                    Practitioner = new Practitioner { Id = 1, FirstName = "Stefan", LastName = "Stefanov" }
                },
                new SparringSession
                {
                    SparringPrtnerName = "Test Partner",
                    SparringResult = SparringResult.Draw,
                    TrainingSession = new TrainingSession { Id = 2, DateOfTheTraining = new DateOnly(2027, 10, 11), Academy = new Academy { Id = 2, AcademyName = "Second Club" } },
                    Practitioner = new Practitioner { Id = 2, FirstName = "Georgi", LastName = "Velkov" }
                });
            await context.SaveChangesAsync();
            var service = new SparringSessionService(new Repository<SparringSession>(context));
            // Act
            var result = await service.GetAllAsync(1);
            // Assert
            Assert.Single(result);
        }
    }
}