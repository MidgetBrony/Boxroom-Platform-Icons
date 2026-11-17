using HarmonyLib;
using MelonLoader;
using MelonLoader.Utils;
using SteamShelf;
using SteamShelf.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace BoxroomPlatformIcons
{
    internal static class PlatformIconRegistry
    {
        private const string PresetPrefix = "boxroom-platform-icons.";
        private const string UserPresetPrefix = PresetPrefix + "user.";
        private static readonly Color32 IconBackingColor = new Color32(32, 32, 49, 255);
        internal const string OpenFolderPresetId = PresetPrefix + "action.open-folder";
        private const string CustomIconInstructions =
            "BOXROOM Platform Icons - Custom Icons\r\n" +
            "\r\n" +
            "Place PNG, JPG, or JPEG icon files in this folder, then reopen the icon picker.\r\n" +
            "Square PNG files with transparent backgrounds are recommended. Transparent\r\n" +
            "areas are automatically matched to the built-in purple icon background.\r\n" +
            "The filename identifies the icon, so renaming or removing a file will make\r\n" +
            "existing game selections fall back to their normal genre icon.\r\n";

        private static readonly string[] Platforms =
        {
            "steam",
            "gog",
            "epic",
            "ea",
            "ubisoft",
            "itch",
            "riot",
            "retroarch",
            "emulator",
            "rom",
            "custom"
        };

        private static readonly Dictionary<string, Texture2D> Cache =
            new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, Texture2D> UserCache =
            new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

        private static readonly MethodInfo LoadImageMethod = FindLoadImageMethod();

        private static Texture2D openFolderIcon;

        private static string CustomIconDirectory =>
            Path.Combine(MelonEnvironment.UserDataDirectory, "BoxroomPlatformIcons", "Icons");

        public static void EnsureCustomIconFolder()
        {
            try
            {
                Directory.CreateDirectory(CustomIconDirectory);
                string instructionsPath = Path.Combine(CustomIconDirectory, "README.txt");
                if (!File.Exists(instructionsPath))
                    File.WriteAllText(instructionsPath, CustomIconInstructions);
            }
            catch (Exception exception)
            {
                MelonLogger.Warning("[BOXROOM Platform Icons] Could not prepare the custom icon folder: " + exception.Message);
            }
        }

        public static void OpenCustomIconFolder()
        {
            EnsureCustomIconFolder();
            if (!FileExtensions.OpenDirectory(CustomIconDirectory))
                MelonLogger.Warning("[BOXROOM Platform Icons] Could not open the custom icon folder.");
        }

        public static Texture2D GetOpenFolderIcon()
        {
            if (openFolderIcon != null)
                return openFolderIcon;

            const int size = 128;
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool vertical = x >= 55 && x <= 72 && y >= 30 && y <= 97;
                    bool horizontal = y >= 55 && y <= 72 && x >= 30 && x <= 97;
                    pixels[y * size + x] = vertical || horizontal
                        ? Color.white
                        : Color.clear;
                }
            }

            openFolderIcon = new Texture2D(size, size);
            openFolderIcon.name = "BOXROOM Platform Icons - Add Custom Icon";
            openFolderIcon.wrapMode = TextureWrapMode.Clamp;
            openFolderIcon.filterMode = FilterMode.Bilinear;
            openFolderIcon.SetPixels(pixels);
            openFolderIcon.Apply(false, true);
            return openFolderIcon;
        }

        public static void Register(SteamLibraryConfig config, bool announce = true)
        {
            GenreIconMap map = config?.GenreIconMap;
            if (map == null)
            {
                MelonLogger.Warning("[BOXROOM Platform Icons] BOXROOM's genre icon map is unavailable.");
                return;
            }

            var presets = new List<BoxIconPreset>();
            if (map.iconPresets != null)
            {
                presets.AddRange(map.iconPresets.Where(preset =>
                    preset == null ||
                    string.IsNullOrEmpty(preset.presetId) ||
                    !preset.presetId.StartsWith(PresetPrefix, StringComparison.OrdinalIgnoreCase)));
            }

            int added = 0;
            foreach (string platform in Platforms)
            {
                Texture2D icon = GetPlatformIcon(platform);
                if (icon == null)
                {
                    MelonLogger.Warning($"[BOXROOM Platform Icons] Could not load the {platform} icon.");
                    continue;
                }

                presets.Add(new BoxIconPreset
                {
                    presetId = PresetPrefix + platform,
                    locKey = string.Empty,
                    iconTexture = icon
                });
                added++;
            }

            int userAdded = RegisterUserIcons(presets);

            map.iconPresets = presets.ToArray();
            if (announce)
                MelonLogger.Msg($"[BOXROOM Platform Icons] Added {added} built-in and {userAdded} custom icons to BOXROOM's case icon picker.");
        }

        private static int RegisterUserIcons(List<BoxIconPreset> presets)
        {
            EnsureCustomIconFolder();
            if (!Directory.Exists(CustomIconDirectory))
                return 0;

            int added = 0;
            var registeredIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            IEnumerable<string> files;
            try
            {
                files = Directory.EnumerateFiles(CustomIconDirectory)
                    .Where(IsSupportedImage)
                    .OrderBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
                    .ToArray();
            }
            catch (Exception exception)
            {
                MelonLogger.Warning("[BOXROOM Platform Icons] Could not scan the custom icon folder: " + exception.Message);
                return 0;
            }

            foreach (string path in files)
            {
                string slug = CreatePresetSlug(Path.GetFileNameWithoutExtension(path));
                if (string.IsNullOrEmpty(slug))
                {
                    MelonLogger.Warning("[BOXROOM Platform Icons] Skipping custom icon with an unusable filename: " + Path.GetFileName(path));
                    continue;
                }

                string presetId = UserPresetPrefix + slug;
                if (!registeredIds.Add(presetId))
                {
                    MelonLogger.Warning("[BOXROOM Platform Icons] Skipping duplicate custom icon ID '" + presetId + "': " + Path.GetFileName(path));
                    continue;
                }

                Texture2D texture = LoadUserIcon(path);
                if (texture == null)
                {
                    MelonLogger.Warning("[BOXROOM Platform Icons] Could not load custom icon: " + Path.GetFileName(path));
                    continue;
                }

                presets.Add(new BoxIconPreset
                {
                    presetId = presetId,
                    locKey = string.Empty,
                    iconTexture = texture
                });
                added++;
            }

            return added;
        }

        private static bool IsSupportedImage(string path)
        {
            string extension = Path.GetExtension(path);
            return extension.Equals(".png", StringComparison.OrdinalIgnoreCase) ||
                   extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                   extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase);
        }

        private static string CreatePresetSlug(string filename)
        {
            var characters = new List<char>(filename.Length);
            bool previousWasSeparator = false;

            foreach (char character in filename.ToLowerInvariant())
            {
                if (char.IsLetterOrDigit(character))
                {
                    characters.Add(character);
                    previousWasSeparator = false;
                }
                else if (!previousWasSeparator && characters.Count > 0)
                {
                    characters.Add('-');
                    previousWasSeparator = true;
                }
            }

            while (characters.Count > 0 && characters[characters.Count - 1] == '-')
                characters.RemoveAt(characters.Count - 1);

            return new string(characters.ToArray());
        }

        private static Texture2D LoadUserIcon(string path)
        {
            string fullPath = Path.GetFullPath(path);
            if (UserCache.TryGetValue(fullPath, out Texture2D cached))
                return cached;

            try
            {
                Texture2D texture = CreateTexture(
                    File.ReadAllBytes(fullPath),
                    "BOXROOM Custom Icon - " + Path.GetFileNameWithoutExtension(fullPath),
                    true);
                if (texture != null)
                    UserCache[fullPath] = texture;
                return texture;
            }
            catch (Exception exception)
            {
                MelonLogger.Warning("[BOXROOM Platform Icons] Failed to read '" + Path.GetFileName(path) + "': " + exception.Message);
                return null;
            }
        }

        private static Texture2D GetPlatformIcon(string platform)
        {
            if (Cache.TryGetValue(platform, out Texture2D texture))
                return texture;

            texture = LoadEmbedded(platform);
            if (texture != null)
                Cache[platform] = texture;

            return texture;
        }

        private static Texture2D LoadEmbedded(string platform)
        {
            string resource =
                "BoxroomPlatformIcons.Resources.PlatformIcons." + platform + ".png";

            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource))
            {
                if (stream == null || LoadImageMethod == null)
                    return null;

                byte[] bytes = new byte[stream.Length];
                int offset = 0;
                while (offset < bytes.Length)
                {
                    int read = stream.Read(bytes, offset, bytes.Length - offset);
                    if (read == 0)
                        break;
                    offset += read;
                }

                if (offset != bytes.Length)
                    return null;

                return CreateTexture(bytes, "BOXROOM Platform Icon - " + platform, false);
            }
        }

        private static Texture2D CreateTexture(byte[] bytes, string textureName, bool matchTransparentBackground)
        {
            if (LoadImageMethod == null || bytes == null || bytes.Length == 0)
                return null;

            Texture2D texture = new Texture2D(2, 2);
            if (!LoadTexture(texture, bytes))
            {
                UnityEngine.Object.Destroy(texture);
                return null;
            }

            texture.name = textureName;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;

            if (matchTransparentBackground)
                MatchTransparentBackground(texture);

            // LoadImage generated mipmaps from the original transparent pixels.
            // Rebuild them after compositing or angled/distant cases sample the
            // old transparent-black mip levels instead of the purple backing.
            texture.Apply(true, true);
            return texture;
        }

        private static void MatchTransparentBackground(Texture2D texture)
        {
            Color32[] pixels = texture.GetPixels32();
            bool changed = false;

            for (int index = 0; index < pixels.Length; index++)
            {
                Color32 pixel = pixels[index];
                if (pixel.a == 255)
                    continue;

                int alpha = pixel.a;
                int inverseAlpha = 255 - alpha;
                pixel.r = (byte)((pixel.r * alpha + IconBackingColor.r * inverseAlpha + 127) / 255);
                pixel.g = (byte)((pixel.g * alpha + IconBackingColor.g * inverseAlpha + 127) / 255);
                pixel.b = (byte)((pixel.b * alpha + IconBackingColor.b * inverseAlpha + 127) / 255);
                pixel.a = 255;
                pixels[index] = pixel;
                changed = true;
            }

            if (changed)
                texture.SetPixels32(pixels);
        }

        private static MethodInfo FindLoadImageMethod()
        {
            try
            {
                Assembly assembly = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(candidate => candidate.GetName().Name == "UnityEngine.ImageConversionModule");
                Type imageConversion = assembly?.GetType("UnityEngine.ImageConversion");
                if (imageConversion == null)
                    return null;

                return imageConversion.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .FirstOrDefault(method =>
                    {
                        if (method.Name != "LoadImage")
                            return false;

                        ParameterInfo[] parameters = method.GetParameters();
                        return parameters.Length >= 2 &&
                               parameters[0].ParameterType == typeof(Texture2D) &&
                               parameters[1].ParameterType == typeof(byte[]);
                    });
            }
            catch (Exception exception)
            {
                MelonLogger.Warning(exception.ToString());
                return null;
            }
        }

        private static bool LoadTexture(Texture2D texture, byte[] bytes)
        {
            try
            {
                object result = LoadImageMethod.GetParameters().Length == 2
                    ? LoadImageMethod.Invoke(null, new object[] { texture, bytes })
                    : LoadImageMethod.Invoke(null, new object[] { texture, bytes, false });

                return result is bool loaded && loaded;
            }
            catch (Exception exception)
            {
                MelonLogger.Warning(exception.ToString());
                return false;
            }
        }
    }
}

namespace BoxroomPlatformIcons.Patches
{
    [HarmonyPatch(typeof(SteamLibrarySystem), nameof(SteamLibrarySystem.Configure))]
    internal static class SteamLibraryConfigurePatch
    {
        private static void Postfix(SteamLibraryConfig config)
        {
            PlatformIconRegistry.Register(config);
        }
    }

    [HarmonyPatch(typeof(Menu_Inspect), "OnClick_OpenIconPicker")]
    internal static class RefreshCustomIconsPatch
    {
        private static void Prefix()
        {
            PlatformIconRegistry.Register(SteamLibrarySystem.GetConfig(), false);
        }
    }

    [HarmonyPatch(typeof(UI_BoxIconPicker), nameof(UI_BoxIconPicker.Open))]
    internal static class AddCustomIconFolderButtonPatch
    {
        private static void Prefix(
            ref IReadOnlyList<UI_BoxIconPicker.Entry> entries,
            ref Action<string> picked)
        {
            var extended = entries != null
                ? new List<UI_BoxIconPicker.Entry>(entries)
                : new List<UI_BoxIconPicker.Entry>();

            extended.RemoveAll(entry => entry.PresetId == PlatformIconRegistry.OpenFolderPresetId);
            extended.Add(new UI_BoxIconPicker.Entry(
                PlatformIconRegistry.OpenFolderPresetId,
                PlatformIconRegistry.GetOpenFolderIcon()));
            entries = extended;

            Action<string> originalPicked = picked;
            picked = presetId =>
            {
                if (presetId == PlatformIconRegistry.OpenFolderPresetId)
                {
                    PlatformIconRegistry.OpenCustomIconFolder();
                    return;
                }

                originalPicked?.Invoke(presetId);
            };
        }
    }
}
