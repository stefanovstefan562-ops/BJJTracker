using BjjTracker.Models;
using BjjTracker.Repositories;
using BjjTracker.Services;
using Moq;
using Xunit;

namespace BjjTracker.Tests.Services
{
    public class PractitionerServiceTests
    {
        [Fact]
        public async Task GetByIdAsync_WhenPractitionerExists_ReturnsPractitioner()
        {
            // Arrange
            var practitioner = new Practitioner { Id = 1, FirstName = "Stefan", LastName = "Stefanov" };
            var mockRepository = new Mock<IRepository<Practitioner>>();
            mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(practitioner);
            var service = new PractitionerService(mockRepository.Object);
            // Act
            var result = await service.GetByIdAsync(1);
            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }
        [Fact]
        public async Task DeleteAsync_WhenPractitionerExists_DeletesAndSaves()
        {
            // Arrange
            var practitioner = new Practitioner { Id = 1, FirstName = "Stefan", LastName = "Stefanov" };
            var mockRepository = new Mock<IRepository<Practitioner>>();
            mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(practitioner);
            var service = new PractitionerService(mockRepository.Object);
            // Act
            await service.DeleteAsync(1);
            // Assert
            mockRepository.Verify(r => r.Delete(practitioner), Times.Once);
            mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
        [Fact]
        public async Task DeleteAsync_WhenPractitionerMissing_DoesNothing()
        {
            // Arrange
            var mockRepository = new Mock<IRepository<Practitioner>>();
            mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Practitioner?)null);
            var service = new PractitionerService(mockRepository.Object);
            // Act
            await service.DeleteAsync(1);
            // Assert
            mockRepository.Verify(r => r.Delete(It.IsAny<Practitioner>()), Times.Never);
            mockRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
        }
        [Fact]
        public async Task CreateAsync_AddsPractitionerAndSaves()
        {
            // Arrange
            var practitioner = new Practitioner { Id = 1, FirstName = "Stefan", LastName = "Stefanov" };
            var mockRepository = new Mock<IRepository<Practitioner>>();
            var service = new PractitionerService(mockRepository.Object);
            // Act
            await service.CreateAsync(practitioner);
            // Assert
            mockRepository.Verify(r => r.AddAsync(practitioner), Times.Once);
            mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
        [Fact]
        public async Task UpdateAsync_UpdatesPractitionerAndSaves()
        {
            // Arrange
            var practitioner = new Practitioner { Id = 1, FirstName = "Stefan", LastName = "Stefanov" };
            var mockRepository = new Mock<IRepository<Practitioner>>();
            var service = new PractitionerService(mockRepository.Object);
            // Act
            await service.UpdateAsync(practitioner);
            // Assert
            mockRepository.Verify(r => r.Update(practitioner), Times.Once);
            mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
        [Fact]
        public async Task GetAllAsync_ReturnsAllPractitioners()
        {
            // Arrange
            using var context = TestDbContextFactory.Create();
            context.Practitioners.AddRange(
                new Practitioner { FirstName = "Stefan", LastName = "Stefanov" },
                new Practitioner { FirstName = "Georgi", LastName = "Velkov" });
            await context.SaveChangesAsync();
            var service = new PractitionerService(new Repository<Practitioner>(context));
            // Act
            var result = await service.GetAllAsync();
            // Assert
            Assert.Equal(2, result.Count);
        }
    }
}
