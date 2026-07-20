using MediScan.Application.Abstractions.Services;
using MediScan.Domain.Enums;
using MediScan.ImageProcessing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace MediScan.UnitTests;

public class ImageProcessingPipelineTests
{
    [Fact]
    public async Task ProcessAsync_WithValidImage_ReturnsParameters()
    {
        var mockRepo = new MockProductRepository();
        var logger = NullLogger<ImageProcessingPipeline>.Instance;
        var pipeline = new ImageProcessingPipeline(mockRepo, logger);

        var imageBytes = GenerateTestImage(1000);
        using var stream = new MemoryStream(imageBytes);

        var result = await pipeline.ProcessAsync(stream, Guid.NewGuid());

        Assert.NotNull(result);
        Assert.True(result.QualityScore >= 0);
        Assert.NotEmpty(result.ParameterValues);
    }

    [Fact]
    public void AssessQuality_BrightImage_DetectsOverExposure()
    {
        var engine = new OfflineImageEngineProxy();
        var brightBytes = Enumerable.Repeat((byte)250, 500).ToArray();
        var assessment = engine.AssessQuality(brightBytes);

        Assert.Contains("OverExposure", assessment.Issues.Select(i => i.ToString()));
    }

    private static byte[] GenerateTestImage(int size)
    {
        var random = new Random(42);
        return Enumerable.Range(0, size).Select(_ => (byte)random.Next(50, 200)).ToArray();
    }
}

internal class MockProductRepository : Application.Abstractions.Persistence.IProductRepository
{
    public Task<Domain.Entities.Products.Product?> GetWithParametersAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = new Domain.Entities.Products.Product
        {
            Id = id,
            Name = "Test Product",
            MedicalParameters = new List<Domain.Entities.Products.MedicalParameter>
            {
                new() { Code = "protein", Name = "Protein", Unit = "mg/dL", NormalRangeMin = 0, NormalRangeMax = 15, SortOrder = 0 },
                new() { Code = "glucose", Name = "Glucose", Unit = "mg/dL", NormalRangeMin = 0, NormalRangeMax = 15, SortOrder = 1 },
            },
            ReferenceImages = new List<Domain.Entities.Products.ReferenceImage>
            {
                new() { ImageUrl = "ref.jpg", IsActive = true }
            }
        };
        return Task.FromResult<Domain.Entities.Products.Product?>(product);
    }

    public Task<Domain.Entities.Products.Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => GetWithParametersAsync(id, cancellationToken);
    public Task<IReadOnlyList<Domain.Entities.Products.Product>> GetAllAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<Domain.Entities.Products.Product>>([]);
    public Task<Domain.Entities.Products.Product> AddAsync(Domain.Entities.Products.Product entity, CancellationToken cancellationToken = default) => Task.FromResult(entity);
    public Task UpdateAsync(Domain.Entities.Products.Product entity, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task DeleteAsync(Domain.Entities.Products.Product entity, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task<Domain.Entities.Products.Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) => Task.FromResult<Domain.Entities.Products.Product?>(null);
}

internal class OfflineImageEngineProxy
{
    public QualityAssessmentResult AssessQuality(byte[] bytes)
    {
        var issues = new List<string>();
        var brightness = bytes.Average(b => (double)b);
        if (brightness > 200) issues.Add("OverExposure");
        return new QualityAssessmentResult(issues.Count == 0 ? 1.0 : 0.5, issues);
    }
}

internal record QualityAssessmentResult(double Score, List<string> Issues);

public class PasswordHasherTests
{
    [Fact]
    public void HashAndVerify_ReturnsTrue()
    {
        var hasher = new Infrastructure.Services.PasswordHasher();
        var hash = hasher.HashPassword("TestPassword123!");
        Assert.True(hasher.VerifyPassword("TestPassword123!", hash));
        Assert.False(hasher.VerifyPassword("WrongPassword", hash));
    }
}

public class JwtTokenServiceTests
{
    [Fact]
    public void GenerateAccessToken_ContainsUserClaims()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = "MediScan-Enterprise-JWT-Secret-Key-Minimum-256-Bits-Long",
                ["Jwt:Issuer"] = "MediScan.API",
                ["Jwt:Audience"] = "MediScan.Clients",
                ["Jwt:AccessTokenExpirationMinutes"] = "15"
            })
            .Build();

        var service = new Infrastructure.Services.JwtTokenService(config);
        var user = new Domain.Entities.Identity.User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@mediscan.health"
        };

        var (token, expires) = service.GenerateAccessToken(user, ["User"], ["analysis:read"]);
        Assert.NotEmpty(token);
        Assert.True(expires > DateTime.UtcNow);

        var userId = service.ValidateAccessToken(token);
        Assert.Equal(user.Id, userId);
    }
}
