using WindowsDecommissionAssistant.Core.Enums;
using WindowsDecommissionAssistant.Core.Interfaces;
using WindowsDecommissionAssistant.Core.Models;

namespace WindowsDecommissionAssistant.Modules.System;

/// <summary>
/// Detects the currently signed-in Windows user profile.
/// This scanner does not modify the computer.
/// </summary>
public sealed class UserProfileScanner : IScannerModule
{
    public string Name => "Windows user profile";

    public string Description =>
        "Detects the currently signed-in Windows user profile.";

    public Task<ScanResult> ScanAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        string userName = Environment.UserName;

        string profilePath = Environment.GetFolderPath(
            Environment.SpecialFolder.UserProfile);

        var finding = new ScanFinding
        {
            Title = $"Windows profile found: {userName}",
            Description =
                "This profile may contain personal documents, browser data, " +
                "application settings, credentials, and other private information.",
            Location = profilePath,
            RiskLevel = RiskLevel.High,
            CanClean = false
        };

        var result = new ScanResult
        {
            ModuleName = Name,
            IsSuccessful = true,
            Findings = new[] { finding }
        };

        return Task.FromResult(result);
    }
}