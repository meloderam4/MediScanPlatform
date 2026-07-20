using MediScan.Application.Abstractions.Services;
using MediScan.Domain.Entities.Identity;
using MediScan.Domain.Entities.Products;
using MediScan.Domain.Enums;
using MediScan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MediScan.Infrastructure.Persistence;

/// <summary>
/// Seeds initial roles, permissions, products, and admin user.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, IServiceProvider services)
    {
        if (await db.Roles.AnyAsync()) return;

        var passwordHasher = services.GetRequiredService<IPasswordHasher>();

        // Roles
        var roles = new[]
        {
            new Role { Name = "SuperAdmin", NormalizedName = "SUPERADMIN", IsSystemRole = true, Priority = 100 },
            new Role { Name = "Admin", NormalizedName = "ADMIN", IsSystemRole = true, Priority = 90 },
            new Role { Name = "Support", NormalizedName = "SUPPORT", IsSystemRole = true, Priority = 80 },
            new Role { Name = "Doctor", NormalizedName = "DOCTOR", IsSystemRole = true, Priority = 50 },
            new Role { Name = "User", NormalizedName = "USER", IsSystemRole = true, Priority = 10 }
        };
        db.Roles.AddRange(roles);

        // Permissions
        var permissions = new List<Permission>
        {
            new() { Name = "analysis:read", Module = "analysis", Action = "read" },
            new() { Name = "analysis:create", Module = "analysis", Action = "create" },
            new() { Name = "analysis:delete", Module = "analysis", Action = "delete" },
            new() { Name = "folder:read", Module = "folder", Action = "read" },
            new() { Name = "folder:create", Module = "folder", Action = "create" },
            new() { Name = "folder:share", Module = "folder", Action = "share" },
            new() { Name = "admin:users", Module = "admin", Action = "users" },
            new() { Name = "admin:doctors", Module = "admin", Action = "doctors" },
            new() { Name = "admin:products", Module = "admin", Action = "products" },
            new() { Name = "admin:settings", Module = "admin", Action = "settings" },
            new() { Name = "ai:analyze", Module = "ai", Action = "analyze" },
            new() { Name = "doctor:access", Module = "doctor", Action = "access" },
            new() { Name = "chat:send", Module = "chat", Action = "send" },
            new() { Name = "subscription:manage", Module = "subscription", Action = "manage" }
        };
        db.Permissions.AddRange(permissions);
        await db.SaveChangesAsync();

        // Role-Permission mappings
        var superAdmin = roles[0];
        foreach (var perm in permissions)
            db.RolePermissions.Add(new RolePermission { RoleId = superAdmin.Id, PermissionId = perm.Id });

        var userRole = roles[4];
        var userPerms = permissions.Where(p => p.Module is "analysis" or "folder" or "chat").ToList();
        foreach (var perm in userPerms)
            db.RolePermissions.Add(new RolePermission { RoleId = userRole.Id, PermissionId = perm.Id });

        // Super Admin user
        var adminUser = new User
        {
            Username = "superadmin",
            Email = "admin@mediscan.health",
            PasswordHash = passwordHasher.HashPassword("Admin@123456"),
            Status = UserStatus.Active,
            EmailConfirmed = true,
            MustChangePassword = false
        };
        db.Users.Add(adminUser);
        await db.SaveChangesAsync();

        db.UserRoles.Add(new UserRole { UserId = adminUser.Id, RoleId = superAdmin.Id });

        // Products with medical parameters
        var urineProduct = new Product
        {
            Name = "Urine Test Strip Kit",
            Slug = "urine-test-strip",
            Description = "Professional urine test strip analysis kit for home monitoring.",
            ShortDescription = "10-parameter urine test strip",
            IsActive = true,
            SortOrder = 1
        };

        var kidneyProduct = new Product
        {
            Name = "Kidney Function Test Kit",
            Slug = "kidney-function-test",
            Description = "Specialized kidney function monitoring test kit.",
            ShortDescription = "Kidney health monitoring",
            IsActive = true,
            SortOrder = 2
        };

        db.Products.AddRange(urineProduct, kidneyProduct);
        await db.SaveChangesAsync();

        var urineParams = new[]
        {
            ("Protein", "protein", "mg/dL", 0m, 15m, 0),
            ("Glucose", "glucose", "mg/dL", 0m, 15m, 1),
            ("Blood", "blood", "Ery/μL", 0m, 10m, 2),
            ("Nitrite", "nitrite", "", 0m, 0m, 3),
            ("Leukocytes", "leukocytes", "Leu/μL", 0m, 25m, 4),
            ("Specific Gravity", "specific_gravity", "", 1.005m, 1.030m, 5),
            ("Ketones", "ketones", "mg/dL", 0m, 5m, 6),
            ("Bilirubin", "bilirubin", "mg/dL", 0m, 0.5m, 7),
            ("PH", "ph", "", 5.0m, 8.0m, 8)
        };

        foreach (var (name, code, unit, min, max, order) in urineParams)
        {
            db.MedicalParameters.Add(new MedicalParameter
            {
                ProductId = urineProduct.Id,
                Name = name,
                Code = code,
                Unit = unit,
                NormalRangeMin = min,
                NormalRangeMax = max,
                SortOrder = order,
                PrimaryColorSpace = ColorSpaceType.Lab
            });
        }

        db.ReferenceImages.Add(new ReferenceImage
        {
            ProductId = urineProduct.Id,
            Name = "Master Reference v1",
            ImageUrl = "reference/urine-test-master.jpg",
            Width = 1920,
            Height = 1080,
            IsActive = true,
            Version = 1
        });

        // Subscription plans
        db.SubscriptionPlans.AddRange(
            new Domain.Entities.Commerce.SubscriptionPlan
            {
                Name = "Free", PlanType = SubscriptionPlanType.Free, Price = 0,
                DurationDays = 365, MaxAnalysesPerMonth = 5, MaxAiRequestsPerMonth = 0
            },
            new Domain.Entities.Commerce.SubscriptionPlan
            {
                Name = "Monthly", PlanType = SubscriptionPlanType.Monthly, Price = 99000,
                DurationDays = 30, MaxAnalysesPerMonth = 50, MaxAiRequestsPerMonth = 0
            },
            new Domain.Entities.Commerce.SubscriptionPlan
            {
                Name = "Premium AI Yearly", PlanType = SubscriptionPlanType.PremiumAi, Price = 990000,
                DurationDays = 365, IncludesAiAnalysis = true, MaxAnalysesPerMonth = 200, MaxAiRequestsPerMonth = 50
            }
        );

        // Sample QR code
        db.QrRegistrationCodes.Add(new QrRegistrationCode
        {
            Code = "MEDISCAN-DEMO-QR-001",
            ProductId = urineProduct.Id,
            Status = QrCodeStatus.Active,
            BatchNumber = "BATCH-2026-001"
        });

        await db.SaveChangesAsync();
    }
}
