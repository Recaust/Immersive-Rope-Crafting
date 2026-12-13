using ImmersiveRope.Config;
using ImmersiveRope.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.Util;

namespace ImmersiveRope.CollectibleBehaviour
{
    public class RopeCraftingTool(Block block) : BlockBehavior(block)
    {
        Dictionary<AssetLocation, int> FiberItems = null;
        List<ItemStack> fiberList = new();

        public override void OnLoaded(ICoreAPI api)
        {
            base.OnLoaded(api);
            if (FiberItems == null)
            {
                FiberItems = ObjectCacheUtil.TryGet<Dictionary<AssetLocation, int>>(api, ImmersiveRopeConfig.CachedFiberSources);
                if (FiberItems == null)
                {
                    FiberItems = ImmersiveRopeModSystem.fiberList;
                    if (FiberItems == null) return;
                }
            }

            if (api.Side != EnumAppSide.Client) return;

            foreach (AssetLocation fiber in FiberItems.Keys)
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
                fiberList.Add(stack);
            }

        }
            
        public override WorldInteraction[] GetPlacedBlockInteractionHelp(IWorldAccessor world, BlockSelection selection, IPlayer forPlayer, ref EnumHandling handling)
        {
            if (!fiberList.Any())
                return base.GetPlacedBlockInteractionHelp(world, selection, forPlayer, ref handling);

            handling = EnumHandling.Handled;
            return
            [
                new WorldInteraction
                {
                    ActionLangCode = ImmersiveRopeConfig.BlockHelpBeginRopeCraft,
                    HotKeyCode = "shift",
                    MouseButton = EnumMouseButton.Right,
                    Itemstacks = fiberList.ToArray()
                }
            ];
        }
        public override bool OnBlockInteractStart(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel, ref EnumHandling handling)
        {
            handling = EnumHandling.PassThrough;
            ItemStack hotbarstack = byPlayer.InventoryManager.ActiveHotbarSlot.Itemstack;
            Block block = world.BlockAccessor.GetBlock(blockSel.Position);

            if (FiberItems == null)
                FiberItems = ObjectCacheUtil.TryGet<Dictionary<AssetLocation, int>>(world.Api, ImmersiveRopeConfig.CachedFiberSources);

            if (FiberItems == null || hotbarstack == null || block == null || !block.Code.BeginsWith("game", "loosestones") || !byPlayer.Entity.Controls.ShiftKey)
            {
                return base.OnBlockInteractStart(world, byPlayer, blockSel, ref handling);
            }
            handling = EnumHandling.PreventSubsequent;
            return true;
        }

        public override bool OnBlockInteractStep(float secondsUsed, IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel, ref EnumHandling handling)
        {
            handling = EnumHandling.PassThrough;
            ItemStack hotbarstack = byPlayer.InventoryManager.ActiveHotbarSlot.Itemstack;
            Block block = world.BlockAccessor.GetBlock(blockSel.Position);

            if (FiberItems == null || hotbarstack == null || block == null || !block.Code.BeginsWith("game", "loosestones") || !byPlayer.Entity.Controls.ShiftKey)
            {
                return base.OnBlockInteractStart(world, byPlayer, blockSel, ref handling);
            }
            handling = EnumHandling.PreventSubsequent;
            return false;
        }
        public override void OnBlockInteractStop(float secondsUsed, IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel, ref EnumHandling handling)
        {
            handling = EnumHandling.PassThrough;
            ItemStack hotbarstack = byPlayer.InventoryManager.ActiveHotbarSlot.Itemstack;
            Block block = world.BlockAccessor.GetBlock(blockSel.Position);

            if (FiberItems == null || hotbarstack == null || block == null || !block.Code.BeginsWith("game", "loosestones") || !byPlayer.Entity.Controls.ShiftKey)
            {
                return;
            }

            if (world.Side != EnumAppSide.Server) return;

            string rockType = block.Code.SecondCodePart();

            foreach (AssetLocation fiberSource in FiberItems.Keys)
            {
                if (fiberSource == hotbarstack.Collectible.Code)
                {
                    handling = EnumHandling.Handled;
                    break;
                }
            }

            if (handling == EnumHandling.PassThrough) return;

            Block unifinishedRope = world.BlockAccessor.GetBlock(new AssetLocation($"immersiverope:unfinishedrope-" + rockType));
            world.BlockAccessor.SetBlock(unifinishedRope.Id, blockSel.Position);

            world.BlockAccessor.SpawnBlockEntity($"immersiverope:BEUnfinishedRope", blockSel.Position);
            var beUnfinishedRope = world.BlockAccessor.GetBlockEntity(blockSel.Position) as BlockEntityUnfinishedRope;
            beUnfinishedRope.RockType = rockType;

            beUnfinishedRope.TryAddingFiber(byPlayer, world, blockSel.Position, FiberItems[hotbarstack.Collectible.Code]);

            world.BlockAccessor.MarkBlockDirty(blockSel.Position);
            world.BlockAccessor.MarkBlockEntityDirty(blockSel.Position);
            return;
        }
    }
}
