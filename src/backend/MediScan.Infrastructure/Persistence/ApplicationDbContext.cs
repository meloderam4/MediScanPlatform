using MediScan.Domain.Entities.Analysis;
using MediScan.Domain.Entities.Commerce;
using MediScan.Domain.Entities.Communication;
using MediScan.Domain.Entities.Content;
using MediScan.Domain.Entities.Identity;
using MediScan.Domain.Entities.Investment;
using MediScan.Domain.Entities.Products;
using MediScan.Domain.Entities.System;
using MediScan.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace MediScan.Infrastructure.Persistence;

/// <summary>
/// Primary EF Core database context for MediScan Platform.
/// Configures all entity mappings, indexes, and global query filters.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // Identity
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<OtpCode> OtpCodes => Set<OtpCode>();
    public DbSet<QrRegistrationCode> QrRegistrationCodes => Set<QrRegistrationCode>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();

    // Users
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<DoctorProfile> DoctorProfiles => Set<DoctorProfile>();
    public DbSet<DoctorDocument> DoctorDocuments => Set<DoctorDocument>();
    public DbSet<DoctorAccessRequest> DoctorAccessRequests => Set<DoctorAccessRequest>();
    public DbSet<DoctorPatientAccess> DoctorPatientAccesses => Set<DoctorPatientAccess>();

    // Products
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductSpecification> ProductSpecifications => Set<ProductSpecification>();
    public DbSet<ProductGalleryItem> ProductGalleryItems => Set<ProductGalleryItem>();
    public DbSet<ProductApplication> ProductApplications => Set<ProductApplication>();
    public DbSet<MedicalParameter> MedicalParameters => Set<MedicalParameter>();
    public DbSet<ReferenceImage> ReferenceImages => Set<ReferenceImage>();

    // Analysis
    public DbSet<Folder> Folders => Set<Folder>();
    public DbSet<FolderShare> FolderShares => Set<FolderShare>();
    public DbSet<Analysis> Analyses => Set<Analysis>();
    public DbSet<AnalysisImage> AnalysisImages => Set<AnalysisImage>();
    public DbSet<ColorAnalysisData> ColorAnalysisData => Set<ColorAnalysisData>();
    public DbSet<AnalysisResult> AnalysisResults => Set<AnalysisResult>();
    public DbSet<AnalysisReport> AnalysisReports => Set<AnalysisReport>();
    public DbSet<AiAnalysisResult> AiAnalysisResults => Set<AiAnalysisResult>();

    // Communication
    public DbSet<ChatRoom> ChatRooms => Set<ChatRoom>();
    public DbSet<ChatParticipant> ChatParticipants => Set<ChatParticipant>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<CallSession> CallSessions => Set<CallSession>();
    public DbSet<CallParticipant> CallParticipants => Set<CallParticipant>();

    // Commerce
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<UserSubscription> UserSubscriptions => Set<UserSubscription>();
    public DbSet<Payment> Payments => Set<Payment>();

    // Content
    public DbSet<TrainingModule> TrainingModules => Set<TrainingModule>();
    public DbSet<TrainingContent> TrainingContents => Set<TrainingContent>();
    public DbSet<WebsiteArticle> WebsiteArticles => Set<WebsiteArticle>();
    public DbSet<WebsitePage> WebsitePages => Set<WebsitePage>();

    // Investment
    public DbSet<Investor> Investors => Set<Investor>();
    public DbSet<InvestmentProposal> InvestmentProposals => Set<InvestmentProposal>();
    public DbSet<InvestmentContract> InvestmentContracts => Set<InvestmentContract>();

    // System
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<SyncQueueItem> SyncQueueItems => Set<SyncQueueItem>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<EmailTemplate> EmailTemplates => Set<EmailTemplate>();
    public DbSet<AppRelease> AppReleases => Set<AppRelease>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Global soft-delete filter
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(Domain.Common.BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(ApplicationDbContext)
                    .GetMethod(nameof(SetSoftDeleteFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
                    .MakeGenericMethod(entityType.ClrType);
                method.Invoke(null, new object[] { modelBuilder });
            }
        }
    }

    private static void SetSoftDeleteFilter<TEntity>(ModelBuilder builder) where TEntity : Domain.Common.BaseEntity
    {
        builder.Entity<TEntity>().HasQueryFilter(e => !e.IsDeleted);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Domain.Common.BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = DateTime.UtcNow;
                    break;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
