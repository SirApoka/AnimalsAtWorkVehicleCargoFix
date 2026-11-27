using System;
using System.Reflection;
using HarmonyLib;
using Vehicles;
using Verse;

namespace AnimalsAtWorkVehicleCargoFix
{
    // Animals at Work - Plowing adds "Cargo: {mass} / 300 kg" (key AAW_InspectCargaison) to the inspect
    // string of every pawn with cargo. The 300 is its animal cart limit, hardcoded, so on vehicles it shows
    // a wrong maximum. On vehicles we swap that one line for the same text with Vehicle Framework's real
    // CargoCapacity. Animals keep AAW's line untouched.
    [StaticConstructorOnStartup]
    internal static class AawCargoLabel
    {
        internal const string Tag = "[Animals at Work Vehicle Cargo Fix]";
        private const string Key = "AAW_InspectCargaison";
        private const float AawCapacity = 300f; // EquipementUtility: "300f - CargoMass(pawn)"

        private static Func<Pawn, float> aawCargoMass;
        private static bool disabled;

        static AawCargoLabel()
        {
            if (!ModsConfig.IsActive("royaltea.animalsatwork.plowing"))
                return;
            try
            {
                MethodInfo cargoMass = AccessTools.Method("AnimalsAtWork.Plowing.EquipementUtility:CargoMass", new[] { typeof(Pawn) });
                MethodInfo target = AccessTools.Method(typeof(Pawn), nameof(Pawn.GetInspectString));
                if (cargoMass == null || target == null || !Key.CanTranslate())
                {
                    Log.Warning($"{Tag} Animals at Work changed (CargoMass, GetInspectString or {Key} not found). Fix not applied.");
                    return;
                }
                aawCargoMass = (Func<Pawn, float>)cargoMass.CreateDelegate(typeof(Func<Pawn, float>));
                var postfix = new HarmonyMethod(typeof(AawCargoLabel), nameof(GetInspectString_Postfix))
                {
                    priority = Priority.Last, // after AAW's own postfix
                    after = new[] { "royaltea.animalsatwork.plowing" },
                };
                new Harmony("SirApoka.AnimalsAtWorkVehicleCargoFix").Patch(target, postfix: postfix);
                Log.Message($"{Tag} Active: vehicle cargo line uses Vehicle Framework capacity.");
            }
            catch (Exception e)
            {
                Log.Error($"{Tag} Failed to patch. Fix not applied. {e}");
            }
        }

        public static void GetInspectString_Postfix(Pawn __instance, ref string __result)
        {
            if (disabled || !(__instance is VehiclePawn vehicle) || __result.NullOrEmpty())
                return;
            try
            {
                float mass = aawCargoMass(vehicle);
                if (mass <= 0f)
                    return;
                string aawLine = Key.Translate(mass.ToString("F0"), AawCapacity.ToString("F0"));
                if (!__result.Contains(aawLine))
                    return;
                float capacity = vehicle.GetStatValue(VehicleStatDefOf.CargoCapacity);
                string ourLine = Key.Translate(mass.ToString("F0"), capacity.ToString("F0"));
                __result = __result.Replace(aawLine, ourLine);
            }
            catch (Exception e)
            {
                disabled = true;
                Log.Error($"{Tag} Error fixing the vehicle cargo line. Disabled for this session. {e}");
            }
        }
    }
}
