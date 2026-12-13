using ImmersiveRope.Config;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;

namespace ImmersiveRope.Content
{
    public class BlockUnfinishedRope : Block
    {
        WorldInteraction[] interactions;
        public Dictionary<AssetLocation, int> FiberItems = new();
        public override void OnLoaded(ICoreAPI api)
        {
            base.OnLoaded(api);

            FiberItems = ObjectCacheUtil.GetOrCreate(api, ImmersiveRopeConfig.CachedFiberSources, () =>
            {
                return ImmersiveRopeModSystem.config.fiberSources.Select((KVPair) => {
                    return KeyValuePair.Create(new AssetLocation(KVPair.Key), KVPair.Value);
                }).ToDictionary();
            });

            if (api.Side != EnumAppSide.Client) return;

            interactions = ObjectCacheUtil.GetOrCreate(api, ImmersiveRopeConfig.UnfinishedRopeBlockInteractions, () =>
            {
                List<ItemStack> fiberlist = new List<ItemStack>();

                foreach(AssetLocation fiber in FiberItems.Keys)
                {
                    CollectibleObject obj;
                    ItemStack stack;
                    obj = api.World.GetItem(fiber);
                    if (obj == null)
                        obj = api.World.GetBlock(fiber);
                    if (obj == null)
                        continue;

                    var stacklist = obj.GetHandBookStacks(api as ICoreClientAPI);
                    if (stacklist == null)
                        continue;
                    else
                        stack = stacklist.PopFirst();
                    fiberlist.Add(stack);
                }

                return new WorldInteraction[] {
                    new WorldInteraction()
                    {
                        ActionLangCode = ImmersiveRopeConfig.BlockHelpAddFiber,
                        HotKeyCode = "shift",
                        MouseButton = EnumMouseButton.Right,
                        Itemstacks = fiberlist.ToArray()
                    },
                    new WorldInteraction()
                    {
                        ActionLangCode = ImmersiveRopeConfig.BlockHelpAddFiberX5,
                        HotKeyCodes = ["ctrl", "shift"],
                        MouseButton = EnumMouseButton.Right,
                        Itemstacks = fiberlist.ToArray()
                    },
                    new WorldInteraction()
                    {
                        ActionLangCode = ImmersiveRopeConfig.BlockHelpBraidRope,
                        MouseButton = EnumMouseButton.Right,
                        RequireFreeHand = true
                    },
                };
            });
        }
        public override bool OnBlockInteractStart(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel)
        {
            bool result = base.OnBlockInteractStart(world, byPlayer, blockSel);

            ItemSlot hotbarSlot = byPlayer.InventoryManager.ActiveHotbarSlot;
            ItemSlot offhandSlot = byPlayer.InventoryManager.OffhandHotbarSlot;
            var be = world.BlockAccessor.GetBlockEntity(blockSel.Position) as BlockEntityUnfinishedRope;

            if (be != null)
            {
                if (!hotbarSlot.Empty)
                {
                    var fibers = FiberItems.Keys.ToList();
                    bool found = false;
                    foreach (var fiber in fibers)
                    {

                        if (fiber == hotbarSlot.Itemstack.Collectible.Code)
                        {
                            found = true;
                        }
                        
                    }
                    if (found) 
                        result = true;
                    else
                    {
                        (api as ICoreClientAPI)?.TriggerIngameError(this,
                            ImmersiveRopeConfig.IngammeErrorInvalidFiber,
                            Lang.Get(ImmersiveRopeConfig.IngammeErrorInvalidFiber));
                        result = false;
                    }
                }
                else if (!offhandSlot.Empty)
                {
                    (api as ICoreClientAPI)?.TriggerIngameError(this,
                        ImmersiveRopeConfig.IngameErrorEmptyHands,
                        Lang.Get(ImmersiveRopeConfig.IngameErrorEmptyHands));
                    result = false;
                }
                else if (be.FiberAmount < be.fiberPerSection)
                {
                    (api as ICoreClientAPI)?.TriggerIngameError(this,
                        ImmersiveRopeConfig.IngameErrorNotEnoughFiber,
                        Lang.Get(ImmersiveRopeConfig.IngameErrorNotEnoughFiber));
                    result = false;
                }
                else
                    result = true;
            }
            return result;
        }
        public override bool OnBlockInteractStep(float secondsUsed, IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel)
        {
            bool result = base.OnBlockInteractStep(secondsUsed, world, byPlayer, blockSel);

            ItemSlot hotbarSlot = byPlayer.InventoryManager.ActiveHotbarSlot;
            ItemSlot offhandSlot = byPlayer.InventoryManager.OffhandHotbarSlot;
            var be = world.BlockAccessor.GetBlockEntity(blockSel.Position) as BlockEntityUnfinishedRope;
            float workTime = ImmersiveRopeModSystem.config.SecondsPerAction;

            if (byPlayer.Entity.Controls.FloorSitting) workTime *= 0.5f;

            if (be != null)
            {
                if (be.currentlyWorking == null)
                {
                    be.currentlyWorking = byPlayer;
                }

                if (be.currentlyWorking.PlayerUID == byPlayer.PlayerUID)
                {
                    if (hotbarSlot.Empty && offhandSlot.Empty && be.FiberAmount >= be.fiberPerSection)
                    {
                        if (secondsUsed < workTime) result = true;
                        else result = false;
                    }
                    else if (!hotbarSlot.Empty)
                    {
                        var fibers = FiberItems.Keys.ToList();
                        foreach (var fiber in fibers)
                        {
                            if (fiber == hotbarSlot.Itemstack.Collectible.Code)
                            {
                                if (world.Side == EnumAppSide.Server)
                                {
                                    int fiberMult = FiberItems[fiber];
                                    be.TryAddingFiber(byPlayer, world, blockSel.Position, fiberMult);
                                }
                                result = false;
                                break;
                            }
                        }
                    }
                }
                else return false;
            }
            
            return result;
        }
        public override void OnBlockInteractStop(float secondsUsed, IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel)
        {
            if (world.Side == EnumAppSide.Client) return;
            base.OnBlockInteractStop(secondsUsed, world, byPlayer, blockSel);

            ItemSlot hotbarSlot = byPlayer.InventoryManager.ActiveHotbarSlot;
            ItemSlot offhandSlot = byPlayer.InventoryManager.OffhandHotbarSlot;
            var be = world.BlockAccessor.GetBlockEntity(blockSel.Position) as BlockEntityUnfinishedRope;
            float workTime = ImmersiveRopeModSystem.config.SecondsPerAction;

            if (byPlayer.Entity.Controls.FloorSitting) workTime *= 0.5f;

            if (be.currentlyWorking == null) return;
            if (be != null)
            {
                if (be.currentlyWorking.PlayerUID == byPlayer.PlayerUID)
                {
                    if (hotbarSlot.Empty && offhandSlot.Empty && be.FiberAmount >= be.fiberPerSection && secondsUsed > workTime)
                    {
                        if (world.Side == EnumAppSide.Server)
                            be.TryBradingRope(byPlayer, world, blockSel.Position);
                    }

                    be.currentlyWorking = null;
                }
            }
        }

        public override WorldInteraction[] GetPlacedBlockInteractionHelp(IWorldAccessor world, BlockSelection selection, IPlayer forPlayer)
        {
            return interactions.Append(base.GetPlacedBlockInteractionHelp(world, selection, forPlayer));
        }

        public override ItemStack[] GetDrops(IWorldAccessor world, BlockPos pos, IPlayer byPlayer, float dropQuantityMultiplier = 1)
        {
            var be = world.BlockAccessor.GetBlockEntity(pos) as BlockEntityUnfinishedRope;
            var stone = world.GetItem(AssetLocation.Create("game:stone-" + be.RockType ));
            return [new ItemStack(stone)];
        }
    }
}
