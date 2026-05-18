using Moq;
using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Api.Repositories;
using PruebaTecnica.Api.Services;

namespace PruebaTecnica.Tests;

public class PatientServiceTests
{
    private readonly Mock<IPatientRepository> _repositoryMock;
    private readonly PatientService _service;

    public PatientServiceTests()
    {
        _repositoryMock = new Mock<IPatientRepository>();
        _service = new PatientService(_repositoryMock.Object);
    }

    // ──────────────────────────────────────────────
    // CreateAsync
    // ──────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_WhenDuplicateDocument_ReturnsFail()
    {
        // Arrange
        var dto = new CreatePatientDto
        {
            DocumentType   = "CC",
            DocumentNumber = "1001001001",
            FirstName      = "Carlos",
            LastName       = "Martínez",
            BirthDate      = new DateTime(1990, 5, 15)
        };

        _repositoryMock
            .Setup(r => r.GetByDocumentAsync("CC", "1001001001"))
            .ReturnsAsync(new Patient { PatientId = 1, DocumentType = "CC", DocumentNumber = "1001001001" });

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Ya existe un paciente", result.Message);
        _repositoryMock.Verify(r => r.CreateAsync(It.IsAny<Patient>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenFutureBirthDate_ReturnsFail()
    {
        // Arrange
        var dto = new CreatePatientDto
        {
            DocumentType   = "CC",
            DocumentNumber = "9999999999",
            FirstName      = "Test",
            LastName       = "User",
            BirthDate      = DateTime.UtcNow.AddDays(1)
        };

        _repositoryMock
            .Setup(r => r.GetByDocumentAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync((Patient?)null);

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("fecha de nacimiento", result.Message);
        _repositoryMock.Verify(r => r.CreateAsync(It.IsAny<Patient>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenValidData_ReturnsOk()
    {
        // Arrange
        var dto = new CreatePatientDto
        {
            DocumentType   = "CC",
            DocumentNumber = "1001001001",
            FirstName      = "Carlos",
            LastName       = "Martínez",
            BirthDate      = new DateTime(1990, 5, 15),
            Email          = "carlos@email.com"
        };

        _repositoryMock
            .Setup(r => r.GetByDocumentAsync("CC", "1001001001"))
            .ReturnsAsync((Patient?)null);

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Patient>()))
            .ReturnsAsync((Patient p) =>
            {
                p.PatientId = 1;
                p.CreatedAt = DateTime.UtcNow;
                return p;
            });

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(1, result.Data.PatientId);
        Assert.Equal("CC", result.Data.DocumentType);
    }

    // ──────────────────────────────────────────────
    // GetByIdAsync
    // ──────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_WhenPatientNotFound_ReturnsFail()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Patient?)null);

        // Act
        var result = await _service.GetByIdAsync(99);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Paciente no encontrado.", result.Message);
    }

    [Fact]
    public async Task GetByIdAsync_WhenPatientExists_ReturnsOk()
    {
        // Arrange
        var patient = new Patient
        {
            PatientId      = 5,
            DocumentType   = "TI",
            DocumentNumber = "2001001003",
            FirstName      = "Juan",
            LastName       = "García",
            BirthDate      = new DateTime(2005, 3, 10),
            CreatedAt      = DateTime.UtcNow
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(patient);

        // Act
        var result = await _service.GetByIdAsync(5);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(5, result.Data.PatientId);
        Assert.Equal("Juan", result.Data.FirstName);
    }

    // ──────────────────────────────────────────────
    // DeleteAsync
    // ──────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_WhenPatientNotFound_ReturnsFail()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Patient?)null);

        // Act
        var result = await _service.DeleteAsync(99);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Paciente no encontrado.", result.Message);
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Patient>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenPatientExists_ReturnsOk()
    {
        // Arrange
        var patient = new Patient { PatientId = 1, FirstName = "Carlos" };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(patient);

        _repositoryMock
            .Setup(r => r.DeleteAsync(patient))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.DeleteAsync(1);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
        _repositoryMock.Verify(r => r.DeleteAsync(patient), Times.Once);
    }

    // ──────────────────────────────────────────────
    // GetPagedAsync
    // ──────────────────────────────────────────────

    [Fact]
    public async Task GetPagedAsync_NormalizesInvalidPagination()
    {
        // Arrange — page=0 y pageSize=200 deben normalizarse a 1 y 100.
        _repositoryMock
            .Setup(r => r.GetPagedAsync(1, 100, null, null))
            .ReturnsAsync(new PagedResult<Patient>
            {
                Page = 1, PageSize = 100, TotalRecords = 0, TotalPages = 0, Items = new()
            });

        // Act
        var result = await _service.GetPagedAsync(0, 200, null, null);

        // Assert
        Assert.True(result.Success);
        _repositoryMock.Verify(r => r.GetPagedAsync(1, 100, null, null), Times.Once);
    }
}
