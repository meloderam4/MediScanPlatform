using MediScan.Application.Abstractions.Persistence;
using MediScan.Domain.Entities.Identity;
using MediScan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MediScan.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _db;
    private Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? _transaction;

    public UnitOfWork(ApplicationDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        => _transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
}

public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly ApplicationDbContext Db;
    protected readonly DbSet<TEntity> Set;

    public Repository(ApplicationDbContext db)
    {
        Db = db;
        Set = db.Set<TEntity>();
    }

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await Set.FindAsync(new object[] { id }, cancellationToken);

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        => await Set.ToListAsync(cancellationToken);

    public virtual async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await Set.AddAsync(entity, cancellationToken);
        return entity;
    }

    public virtual Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Set.Update(entity);
        return Task.CompletedTask;
    }

    public virtual Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Set.Remove(entity);
        return Task.CompletedTask;
    }
}

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext db) : base(db) { }

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
        => Set.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => Set.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<User?> GetByPhoneAsync(string phone, CancellationToken cancellationToken = default)
        => Set.FirstOrDefaultAsync(u => u.PhoneNumber == phone, cancellationToken);

    public Task<User?> GetWithProfileAsync(Guid id, CancellationToken cancellationToken = default)
        => Set.Include(u => u.Profile).FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetWithRolesAsync(Guid id, CancellationToken cancellationToken = default)
        => Set.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
}

public class RefreshTokenRepository : Repository<RefreshToken>, IRefreshTokenRepository
{
    public RefreshTokenRepository(ApplicationDbContext db) : base(db) { }

    public Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
        => Set.FirstOrDefaultAsync(r => r.TokenHash == tokenHash && r.RevokedAt == null, cancellationToken);

    public async Task RevokeAllForUserAsync(Guid userId, string reason, CancellationToken cancellationToken = default)
    {
        var tokens = await Set.Where(r => r.UserId == userId && r.RevokedAt == null).ToListAsync(cancellationToken);
        foreach (var token in tokens)
        {
            token.RevokedAt = DateTime.UtcNow;
            token.RevokedReason = reason;
        }
    }
}

public class QrCodeRepository : Repository<QrRegistrationCode>, IQrCodeRepository
{
    public QrCodeRepository(ApplicationDbContext db) : base(db) { }

    public Task<QrRegistrationCode?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        => Set.Include(q => q.Product).FirstOrDefaultAsync(q => q.Code == code, cancellationToken);
}

public class AnalysisRepository : Repository<Domain.Entities.Analysis.Analysis>, IAnalysisRepository
{
    public AnalysisRepository(ApplicationDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Domain.Entities.Analysis.Analysis>> GetByUserIdAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken = default)
        => await Set.Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public Task<Domain.Entities.Analysis.Analysis?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
        => Set.Include(a => a.Images).ThenInclude(i => i.ColorData)
            .Include(a => a.Results).ThenInclude(r => r.MedicalParameter)
            .Include(a => a.Report)
            .Include(a => a.AiResult)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
}

public class FolderRepository : Repository<Domain.Entities.Analysis.Folder>, IFolderRepository
{
    public FolderRepository(ApplicationDbContext db) : base(db) { }

    public Task<IReadOnlyList<Domain.Entities.Analysis.Folder>> GetByWorkspaceIdAsync(Guid workspaceId, CancellationToken cancellationToken = default)
        => Set.Where(f => f.WorkspaceId == workspaceId && f.ParentFolderId == null)
            .OrderBy(f => f.SortOrder)
            .ToListAsync(cancellationToken)
            .ContinueWith(t => (IReadOnlyList<Domain.Entities.Analysis.Folder>)t.Result, cancellationToken);

    public Task<Domain.Entities.Analysis.Folder?> GetWithChildrenAsync(Guid id, CancellationToken cancellationToken = default)
        => Set.Include(f => f.ChildFolders).Include(f => f.Analyses)
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
}

public class ProductRepository : Repository<Domain.Entities.Products.Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext db) : base(db) { }

    public Task<Domain.Entities.Products.Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
        => Set.FirstOrDefaultAsync(p => p.Slug == slug, cancellationToken);

    public Task<Domain.Entities.Products.Product?> GetWithParametersAsync(Guid id, CancellationToken cancellationToken = default)
        => Set.Include(p => p.MedicalParameters).Include(p => p.ReferenceImages.Where(r => r.IsActive))
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
}
