using System.Collections.Generic;
using System.Diagnostics;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace SWSaber;

public class JobDriver_GatherSlotItem : JobDriver
{
    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
        return true;
    }

    [DebuggerHidden]
    protected override IEnumerable<Toil> MakeNewToils()
    {
        yield return Toils_Reserve.Reserve(TargetIndex.A);
        var goToItem = new Toil
        {
            initAction = () => pawn.pather.StartPath(TargetThingA, PathEndMode.ClosestTouch),
            defaultCompleteMode = ToilCompleteMode.PatherArrival
        };
        goToItem.FailOnDespawnedNullOrForbidden(TargetIndex.A);
        yield return goToItem;
        yield return new Toil
        {
            initAction = () =>
            {
                var item = job.targetA.Thing;
                var itemToLoad = item.def.stackLimit > 1 && item.stackCount > 1 ? item.SplitOff(1) : item;
                if (pawn.equipment.Primary?.TryGetComp<CompSlotLoadable>() is not { } comp)
                {
                    return;
                }

                comp.TryLoadSlot(itemToLoad);
                pawn.equipment.Primary.def.soundInteract?.PlayOneShot(new TargetInfo(pawn.Position, pawn.Map));
            },
            defaultCompleteMode = ToilCompleteMode.Instant
        };
    }
}