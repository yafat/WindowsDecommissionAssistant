using WindowsDecommissionAssistant.Core.Enums;

namespace WindowsDecommissionAssistant.Core.Models;

/// <summary>
/// Represents one item discovered by a scanner.
/// </summary>
public sealed class ScanFinding
{
    public required string Title { get; init; }

    public string? Description { get; init; }

    public string? Location { get; init; }

    public RiskLevel RiskLevel { get; init; }

    public bool CanClean { get; init; }
}