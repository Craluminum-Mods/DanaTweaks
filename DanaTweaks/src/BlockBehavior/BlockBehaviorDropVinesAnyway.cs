using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace DanaTweaks;

public class BlockBehaviorDropVinesAnyway : BlockBehavior
{
    private bool brokenByPlayer;

    public BlockBehaviorDropVinesAnyway(Block block) : base(block) { }

    public override bool IsReplacableBy(Block block, ref EnumHandling handling)
    {
        handling = EnumHandling.PreventDefault;
        return false;
    }

    public override void OnBlockBroken(IWorldAccessor world, BlockPos pos, IPlayer byPlayer, ref EnumHandling handling)
    {
        handling = EnumHandling.PreventDefault;

        brokenByPlayer = byPlayer != null;

        base.OnBlockBroken(world, pos, byPlayer, ref handling);
    }

    public override void OnBlockRemoved(IWorldAccessor world, BlockPos pos, ref EnumHandling handling)
    {
        handling = EnumHandling.PreventDefault;

        if (!brokenByPlayer)
        {
            Block newBlock = world.BlockAccessor.GetBlock(pos, BlockLayersAccess.Solid);
            if (newBlock.Id == 0)
            {
                block.OnBlockBroken(world, pos, null);
            }
            else if (newBlock is not BlockVines)
            {
                // The vine was replaced (e.g. by ground storage) and the new block is already in the world.
                // OnBlockBroken would set it to air and leave its block entity behind, so only drop the vine.
                DropVine(world, pos);
            }
        }

        brokenByPlayer = false;

        base.OnBlockRemoved(world, pos, ref handling);
    }

    private void DropVine(IWorldAccessor world, BlockPos pos)
    {
        if (world.Side != EnumAppSide.Server) return;

        foreach (ItemStack stack in block.GetDrops(world, pos, null) ?? [])
        {
            world.SpawnItemEntity(stack.Clone(), pos);
        }
    }
}