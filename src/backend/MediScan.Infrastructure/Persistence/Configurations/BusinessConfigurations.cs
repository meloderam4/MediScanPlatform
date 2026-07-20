using MediScan.Domain.Entities.Analysis;
using MediScan.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediScan.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Slug).HasMaxLength(200).IsRequired();
        builder.HasIndex(p => p.Slug).IsUnique();
    }
}

public class MedicalParameterConfiguration : IEntityTypeConfiguration<MedicalParameter>
{
    public void Configure(EntityTypeBuilder<MedicalParameter> builder)
    {
        builder.ToTable("medical_parameters");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Name).HasMaxLength(100).IsRequired();
        builder.Property(m => m.Code).HasMaxLength(50).IsRequired();
        builder.HasIndex(m => new { m.ProductId, m.Code }).IsUnique();
    }
}

public class AnalysisConfiguration : IEntityTypeConfiguration<Analysis>
{
    public void Configure(EntityTypeBuilder<Analysis> builder)
    {
        builder.ToTable("analyses");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Title).HasMaxLength(200).IsRequired();
        builder.Property(a => a.ClientId).HasMaxLength(64);
        builder.HasIndex(a => new { a.UserId, a.Status });
        builder.HasIndex(a => a.FolderId);
        builder.HasIndex(a => a.ClientId);
        builder.HasOne(a => a.Report).WithOne(r => r.Analysis).HasForeignKey<AnalysisReport>(r => r.AnalysisId);
        builder.HasOne(a => a.AiResult).WithOne(r => r.Analysis).HasForeignKey<AiAnalysisResult>(r => r.AnalysisId);
    }
}

public class FolderConfiguration : IEntityTypeConfiguration<Folder>
{
    public void Configure(EntityTypeBuilder<Folder> builder)
    {
        builder.ToTable("folders");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Name).HasMaxLength(200).IsRequired();
        builder.HasOne(f => f.ParentFolder).WithMany(f => f.ChildFolders).HasForeignKey(f => f.ParentFolderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(f => new { f.WorkspaceId, f.ParentFolderId });
    }
}

public class UserProfileConfiguration : IEntityTypeConfiguration<Domain.Entities.Users.UserProfile>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Users.UserProfile> builder)
    {
        builder.ToTable("user_profiles");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(p => p.LastName).HasMaxLength(100).IsRequired();
        builder.Property(p => p.NationalIdHash).HasMaxLength(256);
        builder.HasIndex(p => p.UserId).IsUnique();
        builder.HasIndex(p => p.NationalIdHash);
    }
}

public class DoctorProfileConfiguration : IEntityTypeConfiguration<Domain.Entities.Users.DoctorProfile>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Users.DoctorProfile> builder)
    {
        builder.ToTable("doctor_profiles");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.MedicalLicenseNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(d => d.UserId).IsUnique();
        builder.HasIndex(d => d.MedicalLicenseNumber).IsUnique();
    }
}
