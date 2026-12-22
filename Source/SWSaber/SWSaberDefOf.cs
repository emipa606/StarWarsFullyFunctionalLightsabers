using RimWorld;
using Verse;

namespace SWSaber;

[DefOf]
public static class SWSaberDefOf
{
    public static JobDef GatherSlotItem;
    public static JobDef CastDeflectVerb;

    static SWSaberDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(SWSaberDefOf));
    }
}