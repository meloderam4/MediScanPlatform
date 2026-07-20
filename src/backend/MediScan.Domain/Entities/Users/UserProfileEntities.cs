using MediScan.Domain.Common;
using MediScan.Domain.Enums;

namespace MediScan.Domain.Entities.Users;

/// <summary>
/// Extended user profile with medical and personal information.
/// </summary>
public class UserProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string? NationalIdHash { get; set; }
    public bool NationalIdVerified { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public Gender Gender { get; set; } = Gender.Unknown;
    public string? AvatarUrl { get; set; }
    public string? MedicalNotes { get; set; }
    public string? Allergies { get; set; }
    public string? ChronicConditions { get; set; }
    public string? BloodType { get; set; }
    public decimal? HeightCm { get; set; }
    public decimal? WeightKg { get; set; }
    public bool ProfileCompleted { get; set; }
    public DateTime? ProfileCompletedAt { get; set; }

    public User User { get; set; } = null!;
}

/// <summary>
/// Doctor-specific profile requiring admin verification.
/// </summary>
public class DoctorProfile : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; set; }
    public string MedicalLicenseNumber { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public string? HospitalAffiliation { get; set; }
    public int YearsOfExperience { get; set; }
    public string? Bio { get; set; }
    public DoctorVerificationStatus VerificationStatus { get; set; } = DoctorVerificationStatus.Pending;
    public DateTime? VerifiedAt { get; set; }
    public Guid? VerifiedByAdminId { get; set; }
    public string? RejectionReason { get; set; }
    public string? OfficeAddress { get; set; }
    public string? OfficePhone { get; set; }

    public User User { get; set; } = null!;
    public User? VerifiedByAdmin { get; set; }
    public ICollection<DoctorDocument> Documents { get; set; } = new List<DoctorDocument>();
    public ICollection<DoctorAccessRequest> SentAccessRequests { get; set; } = new List<DoctorAccessRequest>();
}

public class DoctorDocument : BaseEntity
{
    public Guid DoctorProfileId { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public bool IsVerified { get; set; }

    public DoctorProfile DoctorProfile { get; set; } = null!;
}

/// <summary>
/// Doctor requests access to view a patient's reports.
/// </summary>
public class DoctorAccessRequest : BaseEntity
{
    public Guid DoctorProfileId { get; set; }
    public Guid PatientUserId { get; set; }
    public DoctorAccessRequestStatus Status { get; set; } = DoctorAccessRequestStatus.Pending;
    public string? Message { get; set; }
    public DateTime? RespondedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    public DoctorProfile DoctorProfile { get; set; } = null!;
    public User Patient { get; set; } = null!;
}

public class DoctorPatientAccess : BaseEntity
{
    public Guid DoctorProfileId { get; set; }
    public Guid PatientUserId { get; set; }
    public Guid GrantedViaRequestId { get; set; }
    public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAt { get; set; }
    public bool CanViewReports { get; set; } = true;
    public bool CanViewFolders { get; set; } = true;

    public DoctorProfile DoctorProfile { get; set; } = null!;
    public User Patient { get; set; } = null!;
}
