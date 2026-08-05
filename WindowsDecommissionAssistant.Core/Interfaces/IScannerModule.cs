using WindowsDecommissionAssistant.Core.Models;

namespace WindowsDecommissionAssistant.Core.Interfaces;

/// <summary>
/// Defines a module that inspects one area of the computer
/// without modifying or deleting anything.
/// </summary>
public interface IScannerModule
{
    string Name { get; }

    string Description { get; }

    Task<ScanResult> ScanAsync(
        CancellationToken cancellationToken = default);
}