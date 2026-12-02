using System.Linq;
using Verse;

namespace Spaceship;

public class PlaceWorker_NotUnderBuilding : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map,
        Thing thingToIgnore = null, Thing thing = null)
    {
        foreach (var cell in GenAdj.OccupiedRect(loc, rot, checkingDef.Size).Cells)
        {
            foreach (var thingDef in cell.GetThingList(map).Select(thingy => thingy.def))
            {
                if (thingDef.category == ThingCategory.Building && thingDef.building.isEdifice ||
                    thingDef == Util_ThingDefOf.LandingPad || thingDef == Util_ThingDefOf.LandingPad.frameDef ||
                    thingDef == Util_ThingDefOf.LandingPad.blueprintDef)
                {
                    return new AcceptanceReport("SpaceAlreadyOccupied".Translate());
                }
            }
        }

        return true;
    }
}