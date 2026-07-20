using MediScan.Domain.Common;
using MediScan.Domain.Enums;

namespace MediScan.Domain.Entities.Analysis;

/// <summary>
/// User-created folder for organizing medical analyses.
/// Supports nested hierarchy and sharing.
/// </summary>
public class Folder : BaseEntity, IAggregateRoot
{
    public Guid WorkspaceId { get; set; }
    public Guid? ParentFolderId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Color { get; set; }
    public string? Icon { get; set; }
    public int SortOrder { get; set; }

    public Workspace Workspace { get; set; } = null!;
    public Folder? ParentFolder { get; set; }
    public ICollection<Folder> ChildFolders { get; set; } = new List<Folder>();
    public ICollection<Analysis> Analyses { get; set; } = new List<Analysis>();
    public ICollection<FolderShare> Shares { get; set; } = new List<FolderShare>();
}

public class FolderShare : BaseEntity
{
    public Guid FolderId { get; set; }
    public Guid SharedWithUserId { get; set; }
    public Guid SharedByUserId { get; set; }
    public FolderPermissionLevel Permission { get; set; } = FolderPermissionLevel.View;
    public DateTime SharedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }

    public Folder Folder { get; set; } = null!;
    public User SharedWithUser { get; set; } = null!;
    public User SharedByUser { get; set; } = null!;
}

/// <summary>
/// A complete medical image analysis session.
/// </summary>
public class Analysis : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; set; }
    public Guid? FolderId { get; set; }
    public Guid ProductId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public AnalysisStatus Status { get; set; } = AnalysisStatus.Draft;
    public DateTime? CompletedAt { get; set; }
    public string? ClientId { get; set; }
    public long ClientTimestamp { get; set; }
    public int SyncVersion { get; set; } = 1;
    public bool IsOfflineCreated { get; set; }
    public DateTime? SyncedAt { get; set; }
    public decimal? OverallQualityScore { get; set; }

    public User User { get; set; } = null!;
    public Folder? Folder { get; set; }
    public Product Product { get; set; } = null!;
    public ICollection<AnalysisImage> Images { get; set; } = new List<AnalysisImage>();
    public ICollection<AnalysisResult> Results { get; set; } = new List<AnalysisResult>();
    public AnalysisReport? Report { get; set; }
    public AiAnalysisResult? AiResult { get; set; }
}

public class AnalysisImage : BaseEntity
{
    public Guid AnalysisId { get; set; }
    public string OriginalUrl { get; set; } = string.Empty;
    public string? ProcessedUrl { get; set; }
    public string? ThumbnailUrl { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public long FileSizeBytes { get; set; }
    public string ContentType { get; set; } = "image/jpeg";
    public decimal QualityScore { get; set; }
    public string? DetectedIssuesJson { get; set; }
    public string? CorrectionAppliedJson { get; set; }
    public decimal? AlignmentScore { get; set; }
    public bool IsAlignedToReference { get; set; }
    public int ProcessingDurationMs { get; set; }

    public Analysis Analysis { get; set; } = null!;
    public ICollection<ColorAnalysisData> ColorData { get; set; } = new List<ColorAnalysisData>();
}

public class ColorAnalysisData : BaseEntity
{
    public Guid AnalysisImageId { get; set; }
    public ColorSpaceType ColorSpace { get; set; }
    public string RegionName { get; set; } = string.Empty;
    public decimal Channel1Mean { get; set; }
    public decimal Channel2Mean { get; set; }
    public decimal Channel3Mean { get; set; }
    public decimal Channel1StdDev { get; set; }
    public decimal Channel2StdDev { get; set; }
    public decimal Channel3StdDev { get; set; }
    public string? HistogramJson { get; set; }

    public AnalysisImage AnalysisImage { get; set; } = null!;
}

public class AnalysisResult : BaseEntity
{
    public Guid AnalysisId { get; set; }
    public Guid MedicalParameterId { get; set; }
    public decimal Value { get; set; }
    public string Unit { get; set; } = string.Empty;
    public ParameterResultStatus Status { get; set; }
    public decimal? NormalRangeMin { get; set; }
    public decimal? NormalRangeMax { get; set; }
    public decimal ConfidenceScore { get; set; }
    public string? Notes { get; set; }

    public Analysis Analysis { get; set; } = null!;
    public MedicalParameter MedicalParameter { get; set; } = null!;
}

public class AnalysisReport : BaseEntity
{
    public Guid AnalysisId { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string? DetailedFindingsJson { get; set; }
    public string? ChartDataJson { get; set; }
    public string? PdfUrl { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public string Language { get; set; } = "fa";

    public Analysis Analysis { get; set; } = null!;
}

public class AiAnalysisResult : BaseEntity
{
    public Guid AnalysisId { get; set; }
    public AiProviderType Provider { get; set; }
    public decimal RiskScore { get; set; }
    public string? DiseaseProbabilitiesJson { get; set; }
    public string? Recommendations { get; set; }
    public string? MedicalExplanation { get; set; }
    public string? RawResponseJson { get; set; }
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    public int ProcessingDurationMs { get; set; }

    public Analysis Analysis { get; set; } = null!;
}
