using WindowsDecommissionAssistant.Core.Interfaces;
using WindowsDecommissionAssistant.Modules.System;

Console.WriteLine("Windows Decommission Assistant");
Console.WriteLine("==============================");
Console.WriteLine();

IReadOnlyList<IScannerModule> scanners =
[
    new UserProfileScanner()
];

foreach (IScannerModule scanner in scanners)
{
    Console.WriteLine($"Scanning: {scanner.Name}");

    try
    {
        var result = await scanner.ScanAsync();

        if (!result.IsSuccessful)
        {
            Console.WriteLine($"  Failed: {result.ErrorMessage}");
            Console.WriteLine();
            continue;
        }

        foreach (var finding in result.Findings)
        {
            Console.WriteLine(
                $"  [{finding.RiskLevel}] {finding.Title}");

            if (!string.IsNullOrWhiteSpace(finding.Location))
            {
                Console.WriteLine(
                    $"  Location: {finding.Location}");
            }

            if (!string.IsNullOrWhiteSpace(finding.Description))
            {
                Console.WriteLine(
                    $"  Description: {finding.Description}");
            }

            Console.WriteLine(
                $"  Automatic cleanup supported: {finding.CanClean}");
        }
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("  Scan was cancelled.");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"  Unexpected error: {ex.Message}");
    }

    Console.WriteLine();
}

Console.WriteLine("Scan completed.");