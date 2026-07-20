using MediScan.Domain.Common;
using MediScan.Domain.Enums;

namespace MediScan.Domain.Entities.Content;

public class TrainingModule : BaseEntity, IAggregateRoot
{
    public Guid? ProductId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; }
    public Language Language { get; set; } = Language.Persian;

    public Product? Product { get; set; }
    public ICollection<TrainingContent> Contents { get; set; } = new List<TrainingContent>();
}

public class TrainingContent : BaseEntity
{
    public Guid ModuleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public ContentType Type { get; set; }
    public string? ContentUrl { get; set; }
    public string? BodyHtml { get; set; }
    public int DurationSeconds { get; set; }
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; }

    public TrainingModule Module { get; set; } = null!;
}

public class WebsiteArticle : BaseEntity, IAggregateRoot
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Excerpt { get; set; }
    public string BodyHtml { get; set; } = string.Empty;
    public string? FeaturedImageUrl { get; set; }
    public string? AuthorName { get; set; }
    public string? Category { get; set; }
    public string[] Tags { get; set; } = Array.Empty<string>();
    public Language Language { get; set; } = Language.Persian;
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public int ViewCount { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}

public class WebsitePage : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string BodyHtml { get; set; } = string.Empty;
    public Language Language { get; set; } = Language.Persian;
    public bool IsPublished { get; set; }
    public int SortOrder { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
