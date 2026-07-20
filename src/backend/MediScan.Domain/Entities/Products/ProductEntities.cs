using MediScan.Domain.Common;
using MediScan.Domain.Enums;

namespace MediScan.Domain.Entities.Products;

/// <summary>
/// Physical medical test product (e.g., urine test strip kit).
/// </summary>
public class Product : BaseEntity, IAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ShortDescription { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public string? ImageUrl { get; set; }
    public string? ManualUrl { get; set; }

    public ICollection<ProductSpecification> Specifications { get; set; } = new List<ProductSpecification>();
    public ICollection<ProductGalleryItem> GalleryItems { get; set; } = new List<ProductGalleryItem>();
    public ICollection<ProductApplication> Applications { get; set; } = new List<ProductApplication>();
    public ICollection<QrRegistrationCode> QrCodes { get; set; } = new List<QrRegistrationCode>();
    public ICollection<MedicalParameter> MedicalParameters { get; set; } = new List<MedicalParameter>();
    public ICollection<ReferenceImage> ReferenceImages { get; set; } = new List<ReferenceImage>();
    public ICollection<TrainingModule> TrainingModules { get; set; } = new List<TrainingModule>();
}

public class ProductSpecification : BaseEntity
{
    public Guid ProductId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int SortOrder { get; set; }

    public Product Product { get; set; } = null!;
}

public class ProductGalleryItem : BaseEntity
{
    public Guid ProductId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public int SortOrder { get; set; }

    public Product Product { get; set; } = null!;
}

public class ProductApplication : BaseEntity
{
    public Guid ProductId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SortOrder { get; set; }

    public Product Product { get; set; } = null!;
}

/// <summary>
/// Admin-defined medical parameter with calibration and normal ranges.
/// </summary>
public class MedicalParameter : BaseEntity, IAggregateRoot
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal NormalRangeMin { get; set; }
    public decimal NormalRangeMax { get; set; }
    public decimal? BorderlineMin { get; set; }
    public decimal? BorderlineMax { get; set; }
    public string? CalibrationCurveJson { get; set; }
    public int DetectionRegionX { get; set; }
    public int DetectionRegionY { get; set; }
    public int DetectionRegionWidth { get; set; }
    public int DetectionRegionHeight { get; set; }
    public ColorSpaceType PrimaryColorSpace { get; set; } = ColorSpaceType.Lab;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public Product Product { get; set; } = null!;
}

/// <summary>
/// Master reference image uploaded by admin for alignment comparison.
/// </summary>
public class ReferenceImage : BaseEntity
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int Width { get; set; }
    public int Height { get; set; }
    public string? FeatureDescriptorsJson { get; set; }
    public bool IsActive { get; set; } = true;
    public int Version { get; set; } = 1;

    public Product Product { get; set; } = null!;
}
