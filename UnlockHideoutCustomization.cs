using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace UnlockHideoutCustomization;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.desze.hideoutctmz";
    public string Name { get; init; } = "Hideout Customization Unlocker";
    public string Author { get; init; } = "desze";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("2.1.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.0");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "CC BY-NC 3.0";
}

[Injectable(TypePriority = OnLoadOrder.PostLoad)]
public class UnlockHideoutCustomization(
    ISptLogger<UnlockHideoutCustomization> logger,
    HideoutTable hideoutTable) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var globals = hideoutTable.Customisation?.Globals;
        if (globals is null)
        {
            logger.Error("Hideout customization data is missing or improperly structured.");
            return Task.CompletedTask;
        }

        var patchedCount = 0;

        foreach (var item in globals)
        {
            if (item.ItemId is null || (item.IsEnabled == true && item.Conditions is not { Count: > 0 }))
            {
                continue;
            }

            item.Conditions = [];
            item.IsEnabled = true;
            patchedCount++;
        }

        if (patchedCount > 0)
        {
            logger.Success($"- Successfully patched {patchedCount} hideout customizations!");
        }
        else
        {
            logger.Info("No matching customizations found to patch.");
        }

        return Task.CompletedTask;
    }
}
