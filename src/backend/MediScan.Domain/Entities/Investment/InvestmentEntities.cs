using MediScan.Domain.Common;
using MediScan.Domain.Enums;

namespace MediScan.Domain.Entities.Investment;

public class Investor : BaseEntity, IAggregateRoot
{
    public Guid? UserId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string? CompanyRegistrationNumber { get; set; }
    public decimal? InvestmentCapacity { get; set; }
    public string? Notes { get; set; }
    public bool IsVerified { get; set; }

    public User? User { get; set; }
    public ICollection<InvestmentProposal> Proposals { get; set; } = new List<InvestmentProposal>();
}

public class InvestmentProposal : BaseEntity, IAggregateRoot
{
    public Guid InvestorId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public string Currency { get; set; } = "IRR";
    public InvestmentProposalStatus Status { get; set; } = InvestmentProposalStatus.Submitted;
    public string? BusinessPlanUrl { get; set; }
    public string? EvaluationNotes { get; set; }
    public decimal? EvaluationScore { get; set; }
    public Guid? ReviewedByAdminId { get; set; }
    public DateTime? ReviewedAt { get; set; }

    public Investor Investor { get; set; } = null!;
    public User? ReviewedByAdmin { get; set; }
    public ICollection<InvestmentContract> Contracts { get; set; } = new List<InvestmentContract>();
}

public class InvestmentContract : BaseEntity
{
    public Guid ProposalId { get; set; }
    public string ContractNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? DocumentUrl { get; set; }
    public DateTime? SignedAt { get; set; }
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public string Status { get; set; } = "Draft";

    public InvestmentProposal Proposal { get; set; } = null!;
}
