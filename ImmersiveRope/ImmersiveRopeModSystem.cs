using HarmonyLib;
using ImmersiveRope.CollectibleBehaviour;
using ImmersiveRope.Config;
using ImmersiveRope.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.API.Server;
using Vintagestory.API.Util;

namespace ImmersiveRope;
public class ImmersiveRopeModSystem : ModSystem
{
    // Called on server and client
    // Useful for registering block/entity classes on both sides
   
    public static ImmersiveRopeConfig config;
    public static Harmony harmony;
    public static Dictionary<AssetLocation, int> fiberList;
    public static List<ItemStack> fiberStackList;
    public static string ModId;

    public override void StartPre(ICoreAPI api)
    {
        ModId = Mod.Info.ModID;
    }

    public override void Start(ICoreAPI api)
    {
        if (api.Side == EnumAppSide.Server) TryToLoadServerConfig(api);

        api.RegisterBlockClass($"{ModId}:BlockUnfinishedRope", typeof(BlockUnfinishedRope));
        api.RegisterBlockEntityClass($"{ModId}:BEUnfinishedRope", typeof(BlockEntityUnfinishedRope));
        api.RegisterBlockBehaviorClass($"{ModId}:RopeCraftingTool", typeof(RopeCraftingTool));
    }

    public override void AssetsLoaded(ICoreAPI api)
    {
        fiberList = ObjectCacheUtil.GetOrCreate(api, ImmersiveRopeConfig.CachedFiberSources, () =>
        {
            return config.fiberSources.Select((KVPair) => {
                return KeyValuePair.Create(new AssetLocation(KVPair.Key), KVPair.Value);
            }).ToDictionary();
        });

    }

    public override void AssetsFinalize(ICoreAPI api)
    {
        if (config != null && config.disableVannilaRopeRecipes)
        {
            List<GridRecipe> to_remove = new();
            foreach (GridRecipe recipe in api.World.GridRecipes)
            {
                if (recipe.Output.Code.Path == "rope")
                {
                    to_remove.Add(recipe);
                }
            }
            
            foreach(GridRecipe recipe in to_remove)
            {
                api.World.GridRecipes.Remove(recipe);
            }
        }
    }
    private void TryToLoadServerConfig(ICoreAPI api)
    {
        //It is important to surround the LoadModConfig function in a try-catch. 
        //If loading the file goes wrong, then the 'catch' block is run.
        try
        {
            config = api.LoadModConfig<ImmersiveRopeConfig>("ImmersiveRopeConfig.json");
            if (config == null) //if the 'MyConfigData.json' file isn't found...
            {
                config = new ImmersiveRopeConfig();
            }
            //Save a copy of the mod config.
            api.StoreModConfig<ImmersiveRopeConfig>(config, "ImmersiveRopeConfig.json");
        }
        catch (Exception e)
        {
            //Couldn't load the mod config... Create a new one with default settings, but don't save it.
            Mod.Logger.Error("Could not load Immersive Rope Crafting config! Loading default settings instead.");
            Mod.Logger.Error(e);
            config = new ImmersiveRopeConfig();
        }
    }

    public override void StartClientSide(ICoreClientAPI api)
    {
        config = new();
        config.SecondsPerAction = api.World.Config.GetInt(ImmersiveRopeConfig.WorldConfig_SecondsPerAction, 1);
        config.TotalSectionsPerRope = api.World.Config.GetInt(ImmersiveRopeConfig.WorldConfig_TotalSectionsPerRope, 16);
        config.disableVannilaRopeRecipes = api.World.Config.GetBool(ImmersiveRopeConfig.WorldConfig_DisableVannilaRopeRecipes, false);
        var fibers = api.World.Config.GetTreeAttribute(ImmersiveRopeConfig.WorldConfig_FiberSourcesDict);
        foreach(var fiber in fibers)
        {
            if(config.fiberSources.ContainsKey(fiber.Key))
                config.fiberSources.Remove(fiber.Key);
            config.fiberSources.Add(fiber.Key, fibers.GetInt(fiber.Key));
        }
    }

    public override void StartServerSide(ICoreServerAPI api)
    {
        TryToLoadServerConfig(api);
        api.World.Config.SetInt(ImmersiveRopeConfig.WorldConfig_SecondsPerAction, config.SecondsPerAction);
        api.World.Config.SetInt(ImmersiveRopeConfig.WorldConfig_TotalSectionsPerRope, config.TotalSectionsPerRope);
        api.World.Config.SetBool(ImmersiveRopeConfig.WorldConfig_DisableVannilaRopeRecipes, config.disableVannilaRopeRecipes);
        var fibers = api.World.Config.GetOrAddTreeAttribute(ImmersiveRopeConfig.WorldConfig_FiberSourcesDict);
        foreach( var fiber in config.fiberSources)
        {
            fibers.SetInt(fiber.Key, fiber.Value);
        }

    }
}