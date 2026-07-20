using MediScan.Application.Abstractions.Persistence;
using MediScan.Application.Abstractions.Services;
using MediScan.Domain.Entities.Analysis;
using MediScan.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediScan.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class AnalysesController : ControllerBase
{
    private readonly IAnalysisRepository _analyses;
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IObjectStorageService _storage;
    private readonly IImageProcessingService _imageProcessing;
    private readonly INotificationService _notifications;

    public AnalysesController(
        IAnalysisRepository analyses, IProductRepository products, IUnitOfWork unitOfWork,
        ICurrentUserService currentUser, IObjectStorageService storage,
        IImageProcessingService imageProcessing, INotificationService notifications)
    {
        _analyses = analyses;
        _products = products;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _storage = storage;
        _imageProcessing = imageProcessing;
        _notifications = notifications;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId!.Value;
        var items = await _analyses.GetByUserIdAsync(userId, page, pageSize, cancellationToken);
        return Ok(items.Select(a => new AnalysisListDto(a.Id, a.Title, a.Status, a.CreatedAt, a.OverallQualityScore)));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var analysis = await _analyses.GetWithDetailsAsync(id, cancellationToken);
        if (analysis == null || analysis.UserId != _currentUser.UserId) return NotFound();
        return Ok(AnalysisMapping.MapToDetailDto(analysis));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAnalysisRequest request, CancellationToken cancellationToken)
    {
        var product = await _products.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null) return BadRequest(new { error = "Invalid product" });

        var analysis = new Analysis
        {
            UserId = _currentUser.UserId!.Value,
            FolderId = request.FolderId,
            ProductId = request.ProductId,
            Title = request.Title,
            Notes = request.Notes,
            Status = AnalysisStatus.Draft,
            ClientId = request.ClientId,
            ClientTimestamp = request.ClientTimestamp,
            IsOfflineCreated = request.IsOfflineCreated
        };

        await _analyses.AddAsync(analysis, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = analysis.Id }, new { analysis.Id });
    }

    [HttpPost("{id:guid}/upload-image")]
    public async Task<IActionResult> UploadImage(Guid id, IFormFile file, CancellationToken cancellationToken)
    {
        var analysis = await _analyses.GetWithDetailsAsync(id, cancellationToken);
        if (analysis == null || analysis.UserId != _currentUser.UserId) return NotFound();

        analysis.Status = AnalysisStatus.Processing;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await using var stream = file.OpenReadStream();
        var objectKey = await _storage.UploadAsync(stream, file.FileName, file.ContentType, "analysis-images", cancellationToken);

        await using var processStream = file.OpenReadStream();
        var result = await _imageProcessing.ProcessAsync(processStream, analysis.ProductId, cancellationToken);

        var analysisImage = new AnalysisImage
        {
            AnalysisId = id,
            OriginalUrl = objectKey,
            QualityScore = result.QualityScore,
            DetectedIssuesJson = System.Text.Json.JsonSerializer.Serialize(result.DetectedIssues),
            CorrectionAppliedJson = System.Text.Json.JsonSerializer.Serialize(result.CorrectionsApplied),
            AlignmentScore = result.AlignmentScore,
            IsAlignedToReference = result.AlignmentScore > 0.7m,
            Width = 0,
            Height = 0,
            FileSizeBytes = file.Length
        };

        analysis.Images.Add(analysisImage);

        foreach (var (paramCode, value) in result.ParameterValues)
        {
            var product = await _products.GetWithParametersAsync(analysis.ProductId, cancellationToken);
            var param = product?.MedicalParameters.FirstOrDefault(p => p.Code == paramCode);
            if (param == null) continue;

            var status = value >= param.NormalRangeMin && value <= param.NormalRangeMax
                ? ParameterResultStatus.Normal
                : ParameterResultStatus.Abnormal;

            analysis.Results.Add(new AnalysisResult
            {
                AnalysisId = id,
                MedicalParameterId = param.Id,
                Value = value,
                Unit = param.Unit,
                Status = status,
                NormalRangeMin = param.NormalRangeMin,
                NormalRangeMax = param.NormalRangeMax,
                ConfidenceScore = result.QualityScore
            });
        }

        analysis.Status = AnalysisStatus.Completed;
        analysis.CompletedAt = DateTime.UtcNow;
        analysis.OverallQualityScore = result.QualityScore;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _notifications.CreateInAppAsync(analysis.UserId, NotificationType.AnalysisReady,
            "Analysis Complete", $"Your analysis '{analysis.Title}' is ready.", cancellationToken: cancellationToken);

        return Ok(new { analysisImage.Id, result.QualityScore, result.ParameterValues });
    }
}

public record CreateAnalysisRequest(Guid ProductId, string Title, Guid? FolderId, string? Notes, string? ClientId, long ClientTimestamp, bool IsOfflineCreated);
public record AnalysisListDto(Guid Id, string Title, AnalysisStatus Status, DateTime CreatedAt, decimal? QualityScore);

public record AnalysisDetailDto(
    Guid Id, string Title, AnalysisStatus Status, DateTime CreatedAt,
    IEnumerable<AnalysisResultDto> Results, decimal? QualityScore);

public record AnalysisResultDto(string ParameterName, decimal Value, string Unit, ParameterResultStatus Status);

static class AnalysisMapping
{
    public static AnalysisDetailDto MapToDetailDto(Analysis a) => new(
        a.Id, a.Title, a.Status, a.CreatedAt,
        a.Results.Select(r => new AnalysisResultDto(r.MedicalParameter?.Name ?? "", r.Value, r.Unit, r.Status)),
        a.OverallQualityScore);
}
