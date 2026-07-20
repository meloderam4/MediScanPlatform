namespace MediScan.Application.Abstractions.Persistence;

/// <summary>
/// Unit of work pattern for transactional database operations.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Generic repository contract for CRUD operations.
/// </summary>
public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default);
}

public interface IUserRepository : IRepository<Domain.Entities.Identity.User>
{
    Task<Domain.Entities.Identity.User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Identity.User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Identity.User?> GetByPhoneAsync(string phone, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Identity.User?> GetWithProfileAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Identity.User?> GetWithRolesAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IAnalysisRepository : IRepository<Domain.Entities.Analysis.Analysis>
{
    Task<IReadOnlyList<Domain.Entities.Analysis.Analysis>> GetByUserIdAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Analysis.Analysis?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IFolderRepository : IRepository<Domain.Entities.Analysis.Folder>
{
    Task<IReadOnlyList<Domain.Entities.Analysis.Folder>> GetByWorkspaceIdAsync(Guid workspaceId, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Analysis.Folder?> GetWithChildrenAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IProductRepository : IRepository<Domain.Entities.Products.Product>
{
    Task<Domain.Entities.Products.Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Products.Product?> GetWithParametersAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IQrCodeRepository : IRepository<Domain.Entities.Identity.QrRegistrationCode>
{
    Task<Domain.Entities.Identity.QrRegistrationCode?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
}

public interface IRefreshTokenRepository : IRepository<Domain.Entities.Identity.RefreshToken>
{
    Task<Domain.Entities.Identity.RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task RevokeAllForUserAsync(Guid userId, string reason, CancellationToken cancellationToken = default);
}
