namespace WindowsDecommissionAssistant.Core.Models;

/// <summary>
/// Contains the result produced by one scanner module.
/// </summary>
public sealed class ScanResult
{
    public required string ModuleName { get; init; }

    public bool IsSuccessful { get; init; }

    public string? ErrorMessage { get; init; }

    public IReadOnlyList<ScanFinding> Findings { get; init; }
        = Array.Empty<ScanFinding>();
}