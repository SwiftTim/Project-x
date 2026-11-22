namespace NCBABudget.API.Configurations;

/// <summary>
/// Strongly-typed binding for the AzureAd section in appsettings.json.
/// </summary>
public class AzureAdConfig
{
    /// <summary>Section key used in appsettings.</summary>
    public const string SectionName = "AzureAd";

    /// <summary>Azure AD authority instance (e.g. https://login.microsoftonline.com/).</summary>
    public string Instance { get; set; } = string.Empty;

    /// <summary>Azure AD Tenant ID (GUID or domain name).</summary>
    public string TenantId { get; set; } = string.Empty;

    /// <summary>Application (client) ID registered in Azure AD.</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>Audience claim expected in incoming JWT tokens (usually api://&lt;ClientId&gt;).</summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>Primary domain of the tenant (e.g. contoso.onmicrosoft.com).</summary>
    public string Domain { get; set; } = string.Empty;

    /// <summary>Space-separated list of delegated scopes exposed by this API.</summary>
    public string Scopes { get; set; } = "access_as_user";
}

/// <summary>
/// Strongly-typed binding for application-specific settings.
/// </summary>
public class AppSettings
{
    /// <summary>Section key used in appsettings.</summary>
    public const string SectionName = "AppSettings";

    /// <summary>Maximum number of Budget Preparers allowed per cycle.</summary>
    public int MaxPreparers { get; set; } = 3;

    /// <summary>Maximum number of delegates per department per cycle.</summary>
    public int MaxDelegatesPerDept { get; set; } = 2;

    /// <summary>Maximum number of Finance resources per cycle.</summary>
    public int MaxFinanceResources { get; set; } = 2;

    /// <summary>Functional currency for the bank (target for FX conversion).</summary>
    public string DefaultCurrency { get; set; } = "KES";

    /// <summary>Number of hours after which an FX rate is considered stale.</summary>
    public int FxRateStaleHours { get; set; } = 24;
}
