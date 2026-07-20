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
public class FoldersController : ControllerBase
{
    private readonly IFolderRepository _folders;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public FoldersController(IFolderRepository folders, IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _folders = folders;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Guid workspaceId, CancellationToken cancellationToken)
    {
        var items = await _folders.GetByWorkspaceIdAsync(workspaceId, cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFolderRequest request, CancellationToken cancellationToken)
    {
        var folder = new Folder
        {
            WorkspaceId = request.WorkspaceId,
            ParentFolderId = request.ParentFolderId,
            Name = request.Name,
            Description = request.Description,
            Color = request.Color ?? "#0F6B73",
            SortOrder = request.SortOrder
        };
        await _folders.AddAsync(folder, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { workspaceId = folder.WorkspaceId }, folder);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFolderRequest request, CancellationToken cancellationToken)
    {
        var folder = await _folders.GetByIdAsync(id, cancellationToken);
        if (folder == null) return NotFound();
        folder.Name = request.Name;
        folder.Description = request.Description;
        folder.Color = request.Color;
        folder.SortOrder = request.SortOrder;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Ok(folder);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var folder = await _folders.GetByIdAsync(id, cancellationToken);
        if (folder == null) return NotFound();
        await _folders.DeleteAsync(folder, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/share")]
    public async Task<IActionResult> Share(Guid id, [FromBody] ShareFolderRequest request, CancellationToken cancellationToken)
    {
        var folder = await _folders.GetByIdAsync(id, cancellationToken);
        if (folder == null) return NotFound();

        folder.Shares.Add(new FolderShare
        {
            FolderId = id,
            SharedWithUserId = request.UserId,
            SharedByUserId = _currentUser.UserId!.Value,
            Permission = request.Permission,
            ExpiresAt = request.ExpiresAt
        });
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Ok(new { message = "Folder shared successfully" });
    }
}

public record CreateFolderRequest(Guid WorkspaceId, string Name, Guid? ParentFolderId, string? Description, string? Color, int SortOrder);
public record UpdateFolderRequest(string Name, string? Description, string? Color, int SortOrder);
public record ShareFolderRequest(Guid UserId, FolderPermissionLevel Permission, DateTime? ExpiresAt);

[ApiController]
[Route("api/v1/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _products;

    public ProductsController(IProductRepository products) => _products = products;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var products = await _products.GetAllAsync(cancellationToken);
        return Ok(products.Where(p => p.IsActive).Select(p => new { p.Id, p.Name, p.Slug, p.ShortDescription, p.ImageUrl }));
    }

    [HttpGet("{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var product = await _products.GetBySlugAsync(slug, cancellationToken);
        return product == null ? NotFound() : Ok(product);
    }
}

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "RequireUser")]
public class ProfileController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public ProfileController(IUserRepository users, IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _users = users;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var user = await _users.GetWithProfileAsync(_currentUser.UserId!.Value, cancellationToken);
        return user == null ? NotFound() : Ok(new { user.Username, user.Email, user.PhoneNumber, Profile = user.Profile });
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var user = await _users.GetWithProfileAsync(_currentUser.UserId!.Value, cancellationToken);
        if (user == null) return NotFound();

        user.Profile ??= new Domain.Entities.Users.UserProfile { UserId = user.Id };
        user.Profile.FirstName = request.FirstName;
        user.Profile.LastName = request.LastName;
        user.Profile.DateOfBirth = request.DateOfBirth;
        user.Profile.Gender = request.Gender;
        user.Profile.MedicalNotes = request.MedicalNotes;
        user.Profile.Allergies = request.Allergies;
        user.Profile.ProfileCompleted = true;
        user.Profile.ProfileCompletedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Ok(user.Profile);
    }
}

public record UpdateProfileRequest(string FirstName, string LastName, DateTime? DateOfBirth, Gender Gender, string? MedicalNotes, string? Allergies);
