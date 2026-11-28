using Newtonsoft.Json;
using System;
using System.IO;

namespace ToonTown_Rewritten_Bot.Utilities
{
    /// <summary>
    /// Stores and persists user preferences between sessions.
    /// </summary>
    public class UserPreferences
    {
        private const string PreferencesFileName = "user_preferences.json";
        internal static string PreferencesFilePath => GetPreferencesFilePath(GameProfile.Current,
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify));
        private static UserPreferences _instance;
        private static readonly object _lock = new object();

        internal static string GetPreferencesFilePath(GameKind game, string localAppData) => Path.Combine(
            GameProfile.GetDataDirectory(game, Path.Combine(localAppData, "Toontown-Rewritten-Bot")),
            PreferencesFileName);

        /// <summary>
        /// Gets the singleton instance of UserPreferences.
        /// </summary>
        public static UserPreferences Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = Load(PreferencesFilePath, Path.Combine(AppPaths.GameDataDirectory, PreferencesFileName));
                        }
                    }
                }
                return _instance;
            }
        }

        // Fishing preferences
        public string FishingLocation { get; set; } = "";
        public int NumberOfCasts { get; set; } = 1;
        public int NumberOfSells { get; set; } = 1;
        public int BiteTimeoutSeconds { get; set; } = 30;
        public bool RandomVariance { get; set; } = false;
        public bool AutoDetectFish { get; set; } = false;
        public bool ShowFishingOverlay { get; set; } = false;
        public string CustomFishingFile { get; set; } = "";
        public int CustomFishingCasts { get; set; } = 1;
        public int CustomFishingSells { get; set; } = 1;
        public bool CustomAutoDetectFish { get; set; } = false;
        public bool CustomWaitForFish { get; set; } = false;
        public int CustomMaxFishWaitSeconds { get; set; } = 20;
        public bool CustomShowOverlay { get; set; } = false;
        public int CustomBiteTimeoutSeconds { get; set; } = 30;
        public bool WaitForFishBeforeCasting { get; set; } = false;
        public int MaxFishWaitSeconds { get; set; } = 20;
        public bool QuickCasting { get; set; } = false;
        public bool BackgroundMode { get; set; } = false;

        // Golf preferences
        public string GolfCourse { get; set; } = "";
        public bool ShowGolfOverlay { get; set; } = true;

        // Doodle preferences
        public string DoodleTrick { get; set; } = "None";
        public int NumberOfFeeds { get; set; } = 1;
        public int NumberOfScratches { get; set; } = 1;
        public bool UnlimitedTraining { get; set; } = false;
        public bool JustFeedDoodle { get; set; } = false;
        public bool JustScratchDoodle { get; set; } = false;
        public bool ShowDoodleOverlay { get; set; } = false;
        public bool DoodleBackgroundMode { get; set; } = false;
        public int TrainingCycles { get; set; } = 1;

        // Gardening preferences
        public bool PlantingBackgroundMode { get; set; } = false;
        public int WaterPlantCount { get; set; } = 2;
        public string FlowerBeanAmount { get; set; } = "";
        public string SelectedFlower { get; set; } = "";
        public string CustomGardeningFile { get; set; } = "";

        // Misc preferences
        public bool KeepProgramOnTop { get; set; } = false;
        public int KeepToonAwakeMinutes { get; set; } = 1;

        // Game control bindings (the keys the user has bound in TTR's Controls screen).
        // Stored as VirtualKeyCode enum names; defaults match TTR's default controls.
        public string ControlForward { get; set; } = "UP";
        public string ControlReverse { get; set; } = "DOWN";
        public string ControlLeft { get; set; } = "LEFT";
        public string ControlRight { get; set; } = "RIGHT";
        public string ControlJump { get; set; } = "CONTROL";

        // Global hotkeys (stop/pause). Stored as WinForms Keys enum names.
        public string HotkeyStop { get; set; } = "F12";
        public string HotkeyPause { get; set; } = "F11";
        public bool HotkeyAllowEscToStop { get; set; } = true;

        /// <summary>
        /// Saves current preferences to file.
        /// </summary>
        public bool Save() => Save(PreferencesFilePath);

        private bool Save(string path)
        {
            try
            {
                string json = JsonConvert.SerializeObject(this, Formatting.Indented);
                WritePreferences(path, json, overwrite: true);
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error("Settings", $"Could not save preferences to '{path}': {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Loads preferences from file or creates new default preferences.
        /// </summary>
        private static UserPreferences Load(string path, string legacyPath)
        {
            string sourcePath = path;
            try
            {
                if (!File.Exists(path)) sourcePath = legacyPath;
                if (!File.Exists(sourcePath)) return new UserPreferences();

                string json = File.ReadAllText(sourcePath);
                var prefs = JsonConvert.DeserializeObject<UserPreferences>(json)
                    ?? throw new JsonSerializationException("The preferences file is empty.");
                if (sourcePath == path) return prefs;

                try { WritePreferences(path, json, overwrite: false); }
                catch (IOException) when (File.Exists(path))
                {
                    // Another instance created the shared settings while this one was importing.
                    return Load(path, path);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    Logger.Warning("Settings", $"Could not migrate preferences to '{path}': {ex.Message}");
                }
                return prefs;
            }
            catch (Exception ex)
            {
                Logger.Error("Settings", $"Could not load preferences from '{sourcePath}': {ex.Message}");
            }

            return new UserPreferences();
        }

        private static void WritePreferences(string path, string json, bool overwrite)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temporaryFile = $"{path}.{Guid.NewGuid():N}.tmp";
            try
            {
                File.WriteAllText(temporaryFile, json);
                File.Move(temporaryFile, path, overwrite);
            }
            finally
            {
                File.Delete(temporaryFile);
            }
        }

        /// <summary>
        /// Resets all preferences to defaults and saves.
        /// </summary>
        public void ResetToDefaults()
        {
            FishingLocation = "";
            NumberOfCasts = 1;
            NumberOfSells = 1;
            BiteTimeoutSeconds = 30;
            RandomVariance = false;
            AutoDetectFish = false;
            ShowFishingOverlay = false;
            CustomFishingFile = "";
            CustomFishingCasts = 1;
            CustomFishingSells = 1;
            CustomAutoDetectFish = false;
            CustomWaitForFish = false;
            CustomMaxFishWaitSeconds = 20;
            CustomShowOverlay = false;
            CustomBiteTimeoutSeconds = 30;
            WaitForFishBeforeCasting = false;
            MaxFishWaitSeconds = 20;
            QuickCasting = false;
            BackgroundMode = false;

            GolfCourse = "";
            ShowGolfOverlay = true;

            DoodleTrick = "None";
            NumberOfFeeds = 1;
            NumberOfScratches = 1;
            UnlimitedTraining = false;
            JustFeedDoodle = false;
            JustScratchDoodle = false;
            ShowDoodleOverlay = false;
            DoodleBackgroundMode = false;
            TrainingCycles = 1;

            PlantingBackgroundMode = false;
            WaterPlantCount = 2;
            FlowerBeanAmount = "";
            SelectedFlower = "";
            CustomGardeningFile = "";

            KeepProgramOnTop = false;
            KeepToonAwakeMinutes = 1;

            ControlForward = "UP";
            ControlReverse = "DOWN";
            ControlLeft = "LEFT";
            ControlRight = "RIGHT";
            ControlJump = "CONTROL";

            HotkeyStop = "F12";
            HotkeyPause = "F11";
            HotkeyAllowEscToStop = true;

            Save();
        }
    }
}
