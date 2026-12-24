using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace BillStorageFilter;

public class BillStorageFilterMod : Mod
{
    public BillStorageFilterMod(ModContentPack content) : base(content)
    {
        new Harmony("zirize.BillStorageFilter").PatchAll(typeof(BillStorageFilterMod).Assembly);
    }
}

// Both storage menus of the bill window ("take to" and "count in") are built by this method.
// Storage the bill cannot use is taken out before vanilla groups the list, so its own submenus
// also hold usable storage only, and comes back behind a single line at the bottom.
[HarmonyPatch(typeof(Dialog_BillConfig), "FillOutputDropdownOptions")]
public static class Patch_FillOutputDropdownOptions
{
    // Folding one line into one line would only add a click.
    private const int MinToFold = 2;

    private static readonly AccessTools.FieldRef<Dialog_BillConfig, Bill_Production> BillOf =
        AccessTools.FieldRefAccess<Dialog_BillConfig, Bill_Production>("bill");

    private static readonly Action<Dialog_BillConfig, List<ISlotGroup>, List<FloatMenuOption>, string, Action<ISlotGroup>> FillSlotGroupOptions =
        AccessTools.MethodDelegate<Action<Dialog_BillConfig, List<ISlotGroup>, List<FloatMenuOption>, string, Action<ISlotGroup>>>(
            AccessTools.Method(typeof(Dialog_BillConfig), "FillSlotGroupOptions"));

    // Set by TakeOutIncompatible, consumed by the postfix of the same call.
    private static List<ISlotGroup> folded;

    public static void Prefix()
    {
        folded = null;
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var getter = AccessTools.PropertyGetter(typeof(HaulDestinationManager), nameof(HaulDestinationManager.AllGroupsListInPriorityOrder));
        bool found = false;
        foreach (CodeInstruction instruction in instructions)
        {
            yield return instruction;
            if (found || !instruction.Calls(getter))
                continue;
            found = true;
            yield return new CodeInstruction(OpCodes.Ldarg_0);
            yield return CodeInstruction.Call(typeof(Patch_FillOutputDropdownOptions), nameof(TakeOutIncompatible));
        }
        if (!found)
            Log.Warning("[Bill Storage Filter] The bill storage menu has changed; it is left as vanilla.");
    }

    public static List<SlotGroup> TakeOutIncompatible(List<SlotGroup> all, Dialog_BillConfig dialog)
    {
        Bill_Production bill = BillOf(dialog);
        var usable = new List<SlotGroup>(all.Count);
        var incompatible = new List<ISlotGroup>();
        foreach (SlotGroup slotGroup in all)
        {
            ISlotGroup target = (ISlotGroup)slotGroup.StorageGroup ?? slotGroup;
            // Vanilla does not list these at all.
            bool unlisted = slotGroup.StorageGroup == null && slotGroup.parent is Building_Storage and not IRenameable;
            if (unlisted || bill.recipe.WorkerCounter.CanPossiblyStore(bill, target))
                usable.Add(slotGroup);
            else if (!incompatible.Contains(target))
                incompatible.Add(target);
        }
        if (incompatible.Count < MinToFold)
            return all;
        folded = incompatible;
        return usable;
    }

    public static void Postfix(Dialog_BillConfig __instance, List<FloatMenuOption> opts, string prefix, Action<ISlotGroup> selected)
    {
        List<ISlotGroup> groups = folded;
        folded = null;
        if (groups == null)
            return;
        opts.Add(new FloatMenuOption("BillStorageFilter.Folded".Translate(groups.Count), () =>
        {
            var list = new List<FloatMenuOption>();
            FillSlotGroupOptions(__instance, groups, list, prefix, selected);
            Find.WindowStack.Add(new FloatMenu(list));
        }));
    }
}
