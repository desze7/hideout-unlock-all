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
}using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace UnlockHideoutCustomization;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.desze.unlockhideoutcustomization";
    public string Name { get; init; } = "Hideout Customization Unlocker";
    public string Author { get; init; } = "desze";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("2.0.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.0");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
}

[Injectable(TypePriority = OnLoadOrder.PostLoad)]
public class UnlockHideoutCustomization(
    ISptLogger<UnlockHideoutCustomization> logger,
    HideoutTable hideoutTable) : IOnLoad
{
    // Every ID is located under database\hideout\customization.json
    // itemId / in-game name / systemName
    private static readonly Dictionary<string, string> CustomisationsToUnlock = new()
    {
        ["675468d8c6e063d76309c60f"] = "Ceiling - Dirty",            // Ceiling_Wallpaper
        ["675468bdb784110b2702fe13"] = "Ceiling - Factory",          // Ceiling_Street
        ["675468cb43b934b1a7089ad7"] = "Ceiling - Gray",             // Ceiling_Strucco
        ["675843aef98f37560b029094"] = "Ceiling - Sunshine",         // Ceiling_Kindergarten
        ["675468a924c9a7ccb509d633"] = "Ceiling - Dropped",          // Ceiling_Prestige
        ["675468937dadca6836092b2a"] = "Ceiling - White",            // Ceiling_Loft
        ["67adaf8b1230c973bb0433a6"] = "Ceiling - Minotaur's Lair",  // Ceiling_Labyrinth
        ["675466d57dadca6836092b26"] = "Floor - English Herringbone",// Floor_Wallpaper
        ["675466a8215930ae4c03ac54"] = "Floor - Factory",            // Floor_Street
        ["6754666c76e1f2b24c0cc956"] = "Floor - Laminate",           // Floor_Loft
        ["6754662cc6e063d76309c607"] = "Floor - Linoleum",           // Floor_Linolium
        ["67adaf95cd47a1ad3f014bc6"] = "Floor - Minotaur's Lair",    // Floor_Labyrinth
        ["683dc6c1baa42e2bb4024922"] = "Floor - Gray Wood",          // Floor_Prestige_2
        ["675466825b7ebafefd0ebc2c"] = "Floor - Luxury",             // Floor_Prestige
        ["675466ea8b3797a0e8038bd2"] = "Floor - Parquet",            // Floor_WoodPlane
        ["675466bcc6e063d76309c609"] = "Floor - Small Tiles",        // Floor_Tile
        ["675844580ec1f5ab030c8ff6"] = "Floor - Synthetic Grass",    // Floor_Kindergarten
        ["675467728b3797a0e8038bd4"] = "Walls - Blue",               // Wall_Blue
        ["675467aa81067119a10938cb"] = "Walls - Brick",              // Wall_Loft
        ["675467e643b934b1a7089ad3"] = "Walls - Factory",            // Wall_Street
        ["675467f4c6e063d76309c60d"] = "Walls - Modest Wallpaper",   // Wall_Wallpaper
        ["675467bb5b7ebafefd0ebc2e"] = "Walls - Orange",             // Wall_Orange
        ["675467c924c9a7ccb509d62f"] = "Walls - Quiet Luxury",       // Wall_Prestige
        ["675467d8b784110b2702fe11"] = "Walls - Red",                // Wall_Red
        ["67adafa1e6a915f9fd050f66"] = "Floor - Minotaur's Lair",    // Wall_Labyrinth
        ["675844d50ec1f5ab030c8ff8"] = "Walls - Tranquility",        // Wall_Kindergarten
        ["67585bf5428877c04c038ee3"] = "Targets - Bear",             // Target_Bear
        ["67585d161840a37ff10ebdd1"] = "Targets - Bottle",           // Target_Boutle
        ["67585d2cd7a2703986067e99"] = "Targets - Colored",          // Target_Color1
        ["6841c7963fcc417de40a676c"] = "Targets - Darts",            // TargetDarts ════════╗
        ["67585d6ab032beb9b5097e96"] = "Targets - Duck",             // Target_Duck         ║
        ["67585cf55ec257bf740a446f"] = "Targets - Hog",              // Target_Boar         ╠══ BSG couldn't keep consistency to save its life
        ["675a99c17b193086ca09e8a9"] = "Targets - Sports",           // Target_White        ║
        ["6841c50c3fcc417de40a676a"] = "Targets - Crow",             // TargetRaven ════════╝
    };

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
            if (item.ItemId is null || !CustomisationsToUnlock.TryGetValue(item.ItemId.Value.ToString(), out var name))
            {
                continue;
            }

            item.Conditions = [];
            item.IsEnabled = true;

            logger.Success($"Customization patched: {name}");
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
