using ImmersiveRope.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Util;
using Vintagestory.GameContent;

namespace ImmersiveRope.Content
{
    
    public class BlockEntityUnfinishedRope : BlockEntity
    {
        SpinLock manualRopelock = new();
        bool locktaken;
        
        public string RockType = "granite";
        private int fiberAmount = 0;
        private int stage = 0;
        public IPlayer currentlyWorking = null;
        public int fiberPerSection = 32 / ImmersiveRopeModSystem.config.TotalSectionsPerRope;

        private string[] currentModel;
        private string ropeEnd;
        public ClothSystem rope;
        private int ropeId = -1;
        public int Stage
        {
            get => stage;
            set
            {
                if (value < 0) value = 0;
                else if (value > ImmersiveRopeModSystem.config.TotalSectionsPerRope)
                    value = ImmersiveRopeModSystem.config.TotalSectionsPerRope;
                stage = value;
            }
        }
        public int FiberAmount
        {
            get => fiberAmount;
            set
            {
                if (value < 0) value = 0;
                else if (value > 32) value = 32;
                fiberAmount = value;
            }
        }
        public override void Initialize(ICoreAPI api)
        {
            base.Initialize(api);
            updateModel();
            getorCreateClothRope(api);
        }
        private void updateModel()
        {
            string[] selectedElements = new string[(Stage * fiberPerSection) + 1];
            selectedElements[0] = "stone/*";

            if (Stage != 0)
            {
                for (int i = 1; i <= (Stage * fiberPerSection) - 1; i++)
                    selectedElements[i] = "rope_section" + i;

                selectedElements[Stage * fiberPerSection] = "rope_section" + (Stage * fiberPerSection) + "/frayed_end" + (Stage * fiberPerSection) + "/*";
                ropeEnd = selectedElements[(Stage * fiberPerSection) - 1];
            }
            ropeEnd = "ropestart";

            currentModel = selectedElements;

            
        }

        public void TryAddingFiber(IPlayer player, IWorldAccessor world, BlockPos pos, int fiberMult)
        {
            if (world.Side == EnumAppSide.Client) return;
            int fiberLimit = 32 - (fiberPerSection * Stage);
            int itemAmount = 1;

            if (FiberAmount < fiberLimit) 
            {
                int missingStages = ImmersiveRopeModSystem.config.TotalSectionsPerRope - Stage;

                if (player.Entity.Controls.CtrlKey)
                {
                    if (missingStages >= 5 * fiberMult) itemAmount = 5;
                    else itemAmount = (missingStages % fiberMult) + 1;
                }

                player.InventoryManager.ActiveHotbarSlot.TakeOut(itemAmount);
                player.InventoryManager.ActiveHotbarSlot.MarkDirty();
                FiberAmount = Math.Min(fiberLimit, FiberAmount + (itemAmount * fiberMult));
                world.BlockAccessor.MarkBlockEntityDirty(pos);
            }
        }

        public void TryBradingRope(IPlayer player, IWorldAccessor world, BlockPos pos)
        {
            if (world.Side == EnumAppSide.Client) return;

            if (Stage < ImmersiveRopeModSystem.config.TotalSectionsPerRope)
            {
                Stage++;
                FiberAmount -= fiberPerSection;
                
                updateModel();
                world.BlockAccessor.MarkBlockEntityDirty(pos);
                world.BlockAccessor.MarkBlockDirty(pos);
            }
            if (Stage == ImmersiveRopeModSystem.config.TotalSectionsPerRope)
            { 
                var rope = world.GetItem(AssetLocation.Create("game:rope"));
                world.SpawnItemEntity(new ItemStack(rope, 1), pos);

                Stage = 0; FiberAmount = 0;
                updateModel();

                world.BlockAccessor.MarkBlockEntityDirty(pos);
                world.BlockAccessor.MarkBlockDirty(pos);
            }
        }
        public override void GetBlockInfo(IPlayer forPlayer, StringBuilder dsc)
        {
            dsc.AppendLine("Available Fiber: " + FiberAmount + $"/{32 - (32/ImmersiveRopeModSystem.config.TotalSectionsPerRope)*Stage}");
            dsc.AppendLine("Work Done: " + Stage + $"/{ImmersiveRopeModSystem.config.TotalSectionsPerRope}");

            base.GetBlockInfo(forPlayer, dsc);
        }

        public override bool OnTesselation(ITerrainMeshPool mesher, ITesselatorAPI tessThreadTesselator)
        {
            ICoreClientAPI capi = Api as ICoreClientAPI;
            MeshData meshData = new MeshData();

            manualRopelock.Enter(ref locktaken);

            Shape shape = capi.TesselatorManager.GetCachedShape(Block.Shape.Base);
            tessThreadTesselator.TesselateShape(Block, shape, out meshData, Block.Shape.RotateXYZCopy, null, currentModel);
            mesher.AddMeshData(meshData);


            manualRopelock.Exit();
            locktaken = false;
            return true;
        }

        private Vec3f getRopeEndOffset(ICoreAPI api)
        {
            Shape shape = api.World.AssetManager.TryGet(AssetLocation.Create("immersiverope:shapes/rope_32_sections.json")).ToObject<Shape>();
            shape.CollectAndResolveReferences(api.Logger, "Unfinished Rope");
            ShapeElement rope_end = shape.GetElementByName(ropeEnd);
            AttachmentPoint point = rope_end.AttachmentPoints[0];

            Matrixf matrix = new(rope_end.GetInverseModelMatrix());
            var vector = matrix.Invert().TransformVector(new Vec4f((float)point.PosX / 16, (float)point.PosY / 16, (float)point.PosZ / 16, 1));
            return new Vec3f(vector);
        }

        private void getorCreateClothRope(ICoreAPI api)
        {
            var clothmanager = api.ModLoader.GetModSystem<ClothManager>();
            ClothSystem Rope = null;
            if (ropeId == -1)
                Rope = clothmanager.GetClothSystemAttachedToBlock(Pos);
            else
                Rope = clothmanager.GetClothSystem(ropeId);

            if (Rope == null)
            {
                Vec3f offset = getRopeEndOffset(api);
                Rope = ClothSystem.CreateRope(api, clothmanager, Pos.ToVec3d(), Pos.ToVec3d() + offset.ToVec3d(), null);
                clothmanager.RegisterCloth(Rope);
                Rope.FirstPoint.PinTo(Pos, offset);
                Rope.FirstPoint.setMass(0);
                Rope.LastPoint.PinTo(Pos.EastCopy(), Vec3f.Zero);
                Rope.LastPoint.setMass(0);
            }

            rope = Rope;
            ropeId = Rope.ClothId;
        }

        public void AttachRopeToPlayer(IPlayer player, IWorldAccessor world)
        {
            ICoreClientAPI capi = world.Api as ICoreClientAPI;

            rope.LastPoint.PinTo(player.Entity, Vec3f.Zero);
        }
        public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldAccessForResolve)
        {
            base.FromTreeAttributes(tree, worldAccessForResolve);
            RockType = tree.GetAsString("rockType", "andesite");
            FiberAmount = tree.GetAsInt("fiberAmount");
            Stage = tree.GetAsInt("stage");
            ropeId = tree.GetAsInt("ropeId");
            
        }

        public override void ToTreeAttributes(ITreeAttribute tree)
        {
            base.ToTreeAttributes(tree);
            tree.SetString("rockType", RockType);
            tree.SetInt("fiberAmount", fiberAmount);
            tree.SetInt("stage", stage);
            tree.SetInt("ropeId", ropeId);
        }
    }
}
