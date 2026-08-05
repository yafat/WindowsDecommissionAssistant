using System;
using System.Collections.Generic;
using System.Text;

namespace WindowsDecommissionAssistant.Core.Enums;

/// <summary>
/// Represents the privacy or security risk of a detected item.
/// </summary>
public enum RiskLevel
{
    None = 0,
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}