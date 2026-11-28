using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace ResizeFilterTab
{
    public static class ResizeHelper
    {
        private static readonly FieldInfo SizeField = AccessTools.Field(typeof(ResizeHelper), nameof(Size));
        private static readonly MethodInfo UpdateSizeMethod = AccessTools.Method(typeof(ResizeHelper), nameof(UpdateSize));
        private static Vector2 Size = new(300f, 480f);

        private static void UpdateSize(ref Vector2 size)
        {
            var settings = ResizeFilterTab.Instance.Settings;
            Size.x = settings.StorageWidth;
            Size.y = settings.StorageHeight;
            size = Size;
        }

        public static IEnumerable<CodeInstruction> TranspileFillTab(FieldInfo sizeField, FieldInfo winSizeField, IEnumerable<CodeInstruction> instructions)
        {
            yield return new CodeInstruction(OpCodes.Ldarg_0);
            yield return new CodeInstruction(OpCodes.Ldflda, sizeField);
            yield return new CodeInstruction(OpCodes.Call, UpdateSizeMethod);
            foreach (var code in instructions)
            {
                if (code.LoadsField(winSizeField, byAddress: true))
                    code.operand = SizeField;
                yield return code;
            }
        }
    }

    [HarmonyPatch(typeof(ITab_Storage), "FillTab")]
    public static class ITabStorageFillTabPatch
    {
        private static readonly FieldInfo SizeField = AccessTools.Field(typeof(ITab_Storage), "size");
        private static readonly FieldInfo WinSizeField = AccessTools.Field(typeof(ITab_Storage), "WinSize");

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return ResizeHelper.TranspileFillTab(SizeField, WinSizeField, instructions);
        }
    }

    [HarmonyPatch(typeof(ITab_PenAnimals), "FillTab")]
    public static class ITabPenAnimalsPatch
    {
        private static readonly FieldInfo SizeField = AccessTools.Field(typeof(ITab_PenAnimals), "size");
        private static readonly FieldInfo WinSizeField = AccessTools.Field(typeof(ITab_PenAnimals), "WinSize");

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return ResizeHelper.TranspileFillTab(SizeField, WinSizeField, instructions);
        }
    }

    [HarmonyPatch(typeof(ITab_PenAutoCut), "FillTab")]
    public static class ITabPenAutoCutPatch
    {
        private static readonly FieldInfo SizeField = AccessTools.Field(typeof(ITab_PenAutoCut), "size");
        private static readonly FieldInfo WinSizeField = AccessTools.Field(typeof(ITab_PenAutoCut), "WinSize");

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return ResizeHelper.TranspileFillTab(SizeField, WinSizeField, instructions);
        }
    }
}
