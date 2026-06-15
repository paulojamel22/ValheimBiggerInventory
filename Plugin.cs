using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using System;

namespace ValheimBiggerInventory
{
    [BepInPlugin(GUID, NAME, VERSION)]
    public class BiggerInventoryPlugin : BaseUnityPlugin
    {
        public const string GUID = "com.github.valheimbiggerinventory";
        public const string NAME = "Bigger Inventory";
        public const string VERSION = "1.0.0";

        private void Awake()
        {
            ExtraRows = Config.Bind("General", "ExtraRows", 4,
                "Number of extra inventory rows to add.");
            ExtraColumns = Config.Bind("General", "ExtraColumns", 0,
                "Number of extra inventory columns to add.");
            Debug = Config.Bind("General", "Debug", false,
                "Enable debug logging (set to true on server for diagnostics).");

            PluginLogger = Logger;

            Harmony.CreateAndPatchAll(typeof(InventoryConstructorPatch));
            Harmony.CreateAndPatchAll(typeof(InventoryGridAwakePatch));
            Harmony.CreateAndPatchAll(typeof(InventoryGridUpdatePatch));

            Logger.LogInfo($"{NAME} v{VERSION} loaded. +{ExtraRows.Value} rows, +{ExtraColumns.Value} cols");
        }

        internal static ConfigEntry<int> ExtraRows { get; private set; }
        internal static ConfigEntry<int> ExtraColumns { get; private set; }
        internal static ConfigEntry<bool> Debug { get; private set; }
        internal static ManualLogSource PluginLogger { get; private set; }
    }

    [HarmonyPatch(typeof(Inventory))]
    [HarmonyPatch(MethodType.Constructor)]
    [HarmonyPatch(new[] { typeof(string), typeof(Sprite), typeof(int), typeof(int) })]
    internal static class InventoryConstructorPatch
    {
        private static void Postfix(Inventory __instance, string name, int w, int h)
        {
            if (name == "Inventory")
            {
                var t = Traverse.Create(__instance);
                t.Field("m_width").SetValue(w + BiggerInventoryPlugin.ExtraColumns.Value);
                t.Field("m_height").SetValue(h + BiggerInventoryPlugin.ExtraRows.Value);
            }
        }
    }

    [HarmonyPatch(typeof(InventoryGrid))]
    [HarmonyPatch("Awake")]
    internal static class InventoryGridAwakePatch
    {
        internal static void Log(string msg)
        {
            if (BiggerInventoryPlugin.Debug.Value)
                BiggerInventoryPlugin.PluginLogger.LogInfo(msg);
        }

        private static readonly System.Collections.Generic.HashSet<int> _resizedIds = new System.Collections.Generic.HashSet<int>();

        internal static void ExpandVisualAncestors(RectTransform gridRoot, int extraRows, float pitch)
        {
            float extraH = extraRows * pitch;
            var current = gridRoot.parent;
            int level = 0;

            while (current != null)
            {
                var rt = current as RectTransform;
                if (rt == null) break;

                bool stretchY = Mathf.Abs(rt.anchorMin.y - rt.anchorMax.y) > 0.01f;
                Log($"Ancestor[{level}]: {rt.name} sizeDelta=({rt.sizeDelta.x:F1},{rt.sizeDelta.y:F1}) " +
                    $"anchorMin=({rt.anchorMin.x:F3},{rt.anchorMin.y:F3}) " +
                    $"anchorMax=({rt.anchorMax.x:F3},{rt.anchorMax.y:F3}) " +
                    $"stretchY={stretchY}");

                var parent = current.parent as RectTransform;
                if (parent != null)
                {
                    for (int i = 0; i < parent.childCount; i++)
                    {
                        var sib = parent.GetChild(i) as RectTransform;
                        if (sib == null || sib == rt) continue;
                        var img = sib.GetComponent<UnityEngine.UI.Image>();
                        if (img != null && img.sprite != null && img.enabled)
                        {
                            bool sibStretchY = Mathf.Abs(sib.anchorMin.y - sib.anchorMax.y) > 0.01f;
                            Log($"  Sibling: {sib.name} sprite={img.sprite.name} " +
                                $"sizeDelta=({sib.sizeDelta.x:F1},{sib.sizeDelta.y:F1}) " +
                                $"stretchY={sibStretchY}");

                            if (!sibStretchY && _resizedIds.Add(sib.GetInstanceID()))
                            {
                                float oldY = sib.sizeDelta.y;
                                sib.sizeDelta = new Vector2(sib.sizeDelta.x, oldY + extraH);
                                Log($"    -> Resized y: {oldY:F1} -> {oldY + extraH:F1}");
                            }
                            else if (!sibStretchY)
                            {
                                Log($"    -> Already resized, skipping");
                            }
                        }
                    }
                }

                if (!stretchY && _resizedIds.Add(rt.GetInstanceID()))
                {
                    float oldY = rt.sizeDelta.y;
                    rt.sizeDelta = new Vector2(rt.sizeDelta.x, oldY + extraH);
                    Log($"  -> Resized y: {oldY:F1} -> {oldY + extraH:F1}");
                }
                else if (!stretchY)
                {
                    Log($"  -> Already resized, skipping");
                }

                current = current.parent;
                level++;
                if (level > 10) break;
            }
        }

        private static void Postfix(InventoryGrid __instance)
        {
            try
            {
                var t = Traverse.Create(__instance);
                int oldH = t.Field("m_height").GetValue<int>();
                int extraRows = BiggerInventoryPlugin.ExtraRows.Value;

                var rect = __instance.m_gridRoot;
                if (rect == null)
                {
                    Log("Awake Postfix: m_gridRoot is null");
                    return;
                }

                float pitch = __instance.m_elementSpace;
                float newH = (oldH + extraRows) * pitch;

                Log($"Awake Postfix: m_height={oldH} extraRows={extraRows} pitch={pitch} newH={newH}");
                Log($"  gridRoot BEFORE: sizeDelta=({rect.sizeDelta.x:F1},{rect.sizeDelta.y:F1}) pivot=({rect.pivot.x:F3},{rect.pivot.y:F3}) parent={rect.parent?.name}");

                rect.sizeDelta = new Vector2(rect.sizeDelta.x, newH);

                if (rect.pivot.y != 1.0f)
                    rect.pivot = new Vector2(0.5f, 1.0f);

                Log($"  gridRoot AFTER: sizeDelta=({rect.sizeDelta.x:F1},{rect.sizeDelta.y:F1}) pivot=({rect.pivot.x:F3},{rect.pivot.y:F3})");

                ExpandVisualAncestors(rect, extraRows, pitch);
            }
            catch (System.Exception ex)
            {
                Log($"EXCEPTION in Awake: {ex.Message}");
            }
        }
    }

    [HarmonyPatch(typeof(InventoryGrid))]
    [HarmonyPatch("UpdateInventory")]
    internal static class InventoryGridUpdatePatch
    {
        private static void Postfix(InventoryGrid __instance)
        {
            try
            {
                var t = Traverse.Create(__instance);
                var rect = __instance.m_gridRoot;
                if (rect == null) return;

                float pitch = __instance.m_elementSpace;
                int curH = t.Field("m_height").GetValue<int>();

                rect.sizeDelta = new Vector2(rect.sizeDelta.x, curH * pitch);
            }
            catch { }
        }
    }

    [HarmonyPatch(typeof(Game))]
    [HarmonyPatch("Start")]
    internal static class GameStartPatch
    {
        private static void Postfix()
        {
            if (ZNet.instance != null && ZNet.instance.IsServer())
            {
                BiggerInventoryPlugin.PluginLogger.LogInfo(
                    $"SERVER config: ExtraRows={BiggerInventoryPlugin.ExtraRows.Value}, " +
                    $"ExtraColumns={BiggerInventoryPlugin.ExtraColumns.Value}. " +
                    $"All players must match these values.");
            }
        }
    }

    [HarmonyPatch(typeof(Game))]
    [HarmonyPatch("SpawnPlayer")]
    internal static class SpawnPlayerPatch
    {
        private static void Postfix()
        {
            if (ZNet.instance == null) return;
            var player = Player.m_localPlayer;
            if (player == null) return;

            var inv = player.GetInventory();
            int expectedW = 8 + BiggerInventoryPlugin.ExtraColumns.Value;
            int expectedH = 4 + BiggerInventoryPlugin.ExtraRows.Value;
            int actualW = inv.GetWidth();
            int actualH = inv.GetHeight();

            if (actualW != expectedW || actualH != expectedH)
            {
                BiggerInventoryPlugin.PluginLogger.LogWarning(
                    $"INVENTORY MISMATCH: got {actualW}x{actualH}, " +
                    $"expected {expectedW}x{expectedH}. " +
                    $"Your ExtraRows/ExtraColumns must match the server.");
            }
            else if (!ZNet.instance.IsServer())
            {
                BiggerInventoryPlugin.PluginLogger.LogInfo(
                    $"Client config OK: {actualW}x{actualH}.");
            }
        }
    }
}
