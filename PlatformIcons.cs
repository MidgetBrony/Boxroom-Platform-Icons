using HarmonyLib;
using MelonLoader;
using Newtonsoft.Json;
using SteamShelf;
using SteamShelf.Placeables;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;


namespace BoxroomPlatformIcons
{
    internal class HelperMeta
    {
        public string Platform = "steam";
    }
    internal static class PlatformIconManager
    {
        private static readonly Dictionary<string, Texture2D> Cache =
            new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

        private static readonly MethodInfo LoadImageMethod;

        static PlatformIconManager()
        {
            try
            {
                Assembly asm = AppDomain.CurrentDomain
                    .GetAssemblies()
                    .FirstOrDefault(a => a.GetName().Name == "UnityEngine.ImageConversionModule");

                if (asm == null)
                {
                    MelonLogger.Warning("[BOXROOM Platform Icons] ImageConversionModule not loaded.");
                    return;
                }

                Type imageConversion = asm.GetType("UnityEngine.ImageConversion");

                if (imageConversion == null)
                {
                    MelonLogger.Warning("[BOXROOM Platform Icons] UnityEngine.ImageConversion not found.");
                    return;
                }

                // Unity usually exposes:
                // LoadImage(Texture2D, byte[])
                // or
                // LoadImage(Texture2D, byte[], bool)

                foreach (MethodInfo method in imageConversion.GetMethods(BindingFlags.Public | BindingFlags.Static))
                {
                    if (method.Name != "LoadImage")
                        continue;

                    ParameterInfo[] p = method.GetParameters();

                    if (p.Length >= 2 &&
                        p[0].ParameterType == typeof(Texture2D) &&
                        p[1].ParameterType == typeof(byte[]))
                    {
                        LoadImageMethod = method;
                        break;
                    }
                }

                if (LoadImageMethod != null)
                    MelonLogger.Msg("[BOXROOM Platform Icons] ImageConversion.LoadImage hooked via reflection.");
                else
                    MelonLogger.Warning("[BOXROOM Platform Icons] Failed to locate ImageConversion.LoadImage.");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning(ex.ToString());
            }
        }

        public static Texture2D GetPlatformIcon(int appId)
        {
            HelperMeta helper = HelperManager.Get(appId);

            string platform = "steam";

            if (helper != null && !string.IsNullOrWhiteSpace(helper.Platform))
                platform = helper.Platform.ToLowerInvariant();

            Texture2D texture;

            if (Cache.TryGetValue(platform, out texture))
                return texture;

            texture = LoadEmbedded(platform);

            if (texture == null && platform != "steam")
                texture = LoadEmbedded("steam");

            if (texture != null)
                Cache[platform] = texture;

            return texture;
        }

        private static Texture2D LoadEmbedded(string platform)
        {
            Assembly asm = Assembly.GetExecutingAssembly();

            string resource =
                "BoxroomPlatformIcons.Resources.PlatformIcons." +
                platform +
                ".png";

            using (Stream stream = asm.GetManifestResourceStream(resource))
            {
                if (stream == null)
                    return null;

                byte[] bytes = new byte[stream.Length];
                stream.Read(bytes, 0, bytes.Length);

                Texture2D tex = new Texture2D(2, 2);

                if (!LoadTexture(tex, bytes))
                {
                    UnityEngine.Object.Destroy(tex);
                    return null;
                }

                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                tex.Apply(false, true);

                return tex;
            }
        }

        private static bool LoadTexture(Texture2D texture, byte[] bytes)
        {
            if (LoadImageMethod == null)
                return false;

            try
            {
                ParameterInfo[] p = LoadImageMethod.GetParameters();

                object result;

                if (p.Length == 2)
                {
                    result = LoadImageMethod.Invoke(null, new object[]
                    {
                    texture,
                    bytes
                    });
                }
                else
                {
                    result = LoadImageMethod.Invoke(null, new object[]
                    {
                    texture,
                    bytes,
                    false
                    });
                }

                return result is bool && (bool)result;
            }
            catch (Exception ex)
            {
                MelonLogger.Warning(ex.ToString());
                return false;
            }
        }
    }
    internal static class HelperManager
    {
        private const string CacheRootV2 = "steam_cache_v2";
        private const string HelperFile = "meta.helper.json";

        private static readonly Dictionary<int, HelperMeta> Helpers = new Dictionary<int, HelperMeta>();

        public static HelperMeta Get(int appId)
        {
            if (Helpers.TryGetValue(appId, out var helper))
                return helper;

            helper = Load(appId);

            if (helper != null)
                Helpers[appId] = helper;

            return helper;
        }

        public static void ApplyAppearance(Renderer renderer, int appId)
        {
            ApplyPlatformIcon(renderer, appId);
        }

        private static void ApplyPlatformIcon(Renderer renderer, int appId)
        {
            if (renderer == null)
                return;

            Texture2D icon = PlatformIconManager.GetPlatformIcon(appId);

            if (icon == null)
                return;

            MaterialHelpers.SetTexture(renderer, 3, icon);
        }

        private static HelperMeta Load(int appId)
        {
            string helperPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "AppData", "LocalLow", "NestedLoop", "BOXROOM",
                CacheRootV2, appId.ToString(), HelperFile);

            if (!File.Exists(helperPath))
                return null;

            return JsonConvert.DeserializeObject<HelperMeta>(File.ReadAllText(helperPath));
        }

    }
}

namespace BoxroomPlatformIcons.Patches
{
    [HarmonyPatch(typeof(Box), "HandleMetadataReady")]
    internal static class BoxInspectAppearancePatch
    {
        private static readonly FieldInfo BoxRendererField =
            AccessTools.Field(typeof(Box), "boxRenderer");

        static void Postfix(Box __instance, SteamGameData game)
        {
            if (__instance == null || game == null)
                return;

            Renderer renderer = BoxRendererField?.GetValue(__instance) as Renderer;

            HelperManager.ApplyAppearance(renderer, game.AppId);
        }
    }

    [HarmonyPatch(typeof(PlacedBoxProp), "HandleMetadataReady")]
    internal static class PlacedBoxPropAppearancePatch
    {
        private static readonly FieldInfo RendField =
            AccessTools.Field(typeof(PlacedBoxProp), "rend");

        static void Postfix(PlacedBoxProp __instance, SteamGameData game)
        {
            if (__instance == null || game == null)
                return;

            Renderer renderer = RendField?.GetValue(__instance) as Renderer;

            HelperManager.ApplyAppearance(renderer, game.AppId);
        }
    }

    [HarmonyPatch(typeof(ShelfBox), "HandleMetadataReady")]
    internal static class ShelfBoxAppearancePatch
    {
        static void Postfix(ShelfBox __instance, SteamGameData game)
        {
            if (__instance == null || game == null)
                return;

            HelperManager.ApplyAppearance(__instance.rend, game.AppId);
        }
    }
}
