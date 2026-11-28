using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToonTown_Rewritten_Bot.Models;
using ToonTown_Rewritten_Bot.Services;
using ToonTown_Rewritten_Bot.Services.FishingLocationsWalking;
using ToonTown_Rewritten_Bot.Utilities;
using ToonTown_Rewritten_Bot.Views;

namespace ToonTown_Rewritten_Bot
{
    public partial class MainForm : Form
    {
        private CoordinatesManager _coordinatesManagerService = new CoordinatesManager();
        private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        private FishingService _fishingService = new FishingService();
        private FishingOverlayForm _fishingOverlay;
        private GlobalKeyboardHook _globalKeyboardHook;
        private readonly AutomationSessionGate _automationSessions = new();

        private IDisposable TryBeginAutomation(string name, bool? backgroundInput = null)
        {
            var lockedControls = new Control[] { Settings, Dev, backgroundModeCheckBox, customBackgroundMode, plantingBackgroundModeCheckBox,
                editScanAreaBtn, calibrateColorsBtn, createCustomFishingActionsBtn, wizardCustomFishingBtn,
                createCustomGolfActionsBtn, wizardCustomGolfBtn, wizardCustomGardeningBtn,
                editCustomGardeningBtn, calibrateGardeningBtn }
                .Concat(Controls.Find("customScanAreaButton", true))
                .Concat(Controls.Find("customPondColorsButton", true))
                .ToDictionary(control => control, control => control.Enabled);
            bool previousBackgroundInput = CoreFunctionality.UseBackgroundInput;
            var session = _automationSessions.TryEnter(name, () =>
            {
                if (backgroundInput.HasValue) CoreFunctionality.UseBackgroundInput = previousBackgroundInput;
                foreach (var entry in lockedControls) entry.Key.Enabled = entry.Value;
                UpdateGardeningControls();
            });
            if (session == null)
            {
                MessageBox.Show(this, $"{_automationSessions.ActiveName} is still running or stopping. Stop it and wait for cleanup before starting another activity.",
                    "Activity in progress", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            if (backgroundInput.HasValue) CoreFunctionality.UseBackgroundInput = backgroundInput.Value;
            foreach (var control in lockedControls.Keys) control.Enabled = false;
            return session;
        }
        private string _cancellationReason;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        /// <summary>
        /// Gets the fishing overlay form if it's active.
        /// </summary>
        public FishingOverlayForm FishingOverlay => _fishingOverlay;
        public MainForm() : this(true) { }

        // Allows layout checks without installing hooks, checking updates, or loading user files.
        internal MainForm(bool initializeRuntime)
        {
            InitializeComponent();
            InitializeFishingLayout();
            InitializeHomeLayout();
            InitializeGardeningLayout();
            InitializeActivityLayouts();
            InitializeSettingsLayout();
            InitializeDevLayout();
            ApplyGameProfile();

            // Set version and author from global settings
            mainVersionLabel.Text = $"v{GlobalSettings.ApplicationInfo.Version}";
            mainAuthorLabel.Text = $"by {GlobalSettings.ApplicationInfo.Author}";

            // Hide Racing tab
            tabControl1.TabPages.Remove(Racing);
            UpdateShortcutLabels();
            if (!initializeRuntime) return;

            // Enable keyboard shortcuts (local - when bot has focus)
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;

            // Enable global keyboard hook (works even when game has focus)
            _globalKeyboardHook = new GlobalKeyboardHook();
            _globalKeyboardHook.KeyPressed += GlobalKeyboardHook_KeyPressed;
            if (!_globalKeyboardHook.Start())
            {
                MessageBox.Show(
                    $"Global keyboard shortcuts could not start (Windows error {_globalKeyboardHook.LastErrorCode}).\n\n" +
                    "F11/F12/Esc shortcuts and custom path recording may not work. Restart the bot and make " +
                    "sure the bot and Toontown are running at the same administrator level.",
                    "Keyboard Shortcuts Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            // Clean up hook when form closes
            this.FormClosing += MainForm_FormClosing;

            // Check if a new version of the program is available
            GithubReleaseChecker.CheckForNewVersion().ContinueWith(t =>
            {
                if (t.IsFaulted)
                {
                    MessageBox.Show("Error checking for updates: " + t.Exception.Flatten().InnerException.Message);
                }
            }, TaskScheduler.FromCurrentSynchronizationContext()); // Ensures the continuation runs on the UI thread

            CoreFunctionality.EnsureAllEmbeddedJsonFilesExist();

            // Load custom actions for Golf, Custom Fishing, and Gardening tabs
            LoadCustomActions("Golf", customGolfFilesComboBox);
            LoadCustomActions("Fishing", customFishingFilesComboBox);
            LoadCustomActions("Gardening", customGardeningFilesComboBox);

            CoordinatesManager.ReadCoordinates();
            LoadCoordinatesIntoResetBox();
            doodleTrickComboBox.SelectedIndex = 0; // clean this up/move this eventually
            LoadTemplateItemsComboBox();

            // Load saved user preferences
            LoadUserPreferences();
            UpdateFishingWaitControls();

            // Populate the Settings tab preferences display
            RefreshPreferencesDisplay();
        }

        /// <summary>
        /// Loads user preferences from file and applies them to UI controls.
        /// </summary>
        private void LoadUserPreferences()
        {
            var prefs = UserPreferences.Instance;

            // Fishing preferences
            if (!string.IsNullOrEmpty(prefs.FishingLocation))
            {
                int index = fishingLocationscomboBox.FindStringExact(prefs.FishingLocation);
                if (index >= 0) fishingLocationscomboBox.SelectedIndex = index;
            }
            numericUpDownCasts.Value = Math.Max(numericUpDownCasts.Minimum, Math.Min(numericUpDownCasts.Maximum, prefs.NumberOfCasts));
            numericUpDownSells.Value = Math.Max(numericUpDownSells.Minimum, Math.Min(numericUpDownSells.Maximum, prefs.NumberOfSells));
            numericUpDownBiteTimeout.Value = Math.Max(numericUpDownBiteTimeout.Minimum, Math.Min(numericUpDownBiteTimeout.Maximum, prefs.BiteTimeoutSeconds));
            randomFishingCheckBox.Checked = prefs.RandomVariance;
            autoDetectFishCheckBox.Checked = prefs.AutoDetectFish;
            waitForFishCheckBox.Checked = prefs.WaitForFishBeforeCasting;
            numericUpDownWaitAttempts.Value = Math.Max(numericUpDownWaitAttempts.Minimum, Math.Min(numericUpDownWaitAttempts.Maximum, prefs.MaxFishWaitSeconds));
            showOverlayCheckBox.Checked = prefs.ShowFishingOverlay;
            quickCastingCheckBox.Checked = prefs.QuickCasting;
            backgroundModeCheckBox.Checked = prefs.BackgroundMode;
            CoreFunctionality.UseBackgroundInput = prefs.BackgroundMode;

            // Custom Fishing preferences
            if (!string.IsNullOrEmpty(prefs.CustomFishingFile))
            {
                SelectFishingRouteFile(prefs.CustomFishingFile);
            }
            numericUpDownCustomCasts.Value = Math.Max(numericUpDownCustomCasts.Minimum, Math.Min(numericUpDownCustomCasts.Maximum, prefs.CustomFishingCasts));
            numericUpDownCustomSells.Value = Math.Max(numericUpDownCustomSells.Minimum, Math.Min(numericUpDownCustomSells.Maximum, prefs.CustomFishingSells));
            customAutoDetectFishCheckBox.Checked = prefs.CustomAutoDetectFish;
            customWaitForFishCheckBox.Checked = prefs.CustomWaitForFish;
            customNumericUpDownWait.Value = Math.Max(customNumericUpDownWait.Minimum, Math.Min(customNumericUpDownWait.Maximum, prefs.CustomMaxFishWaitSeconds));
            customShowOverlayCheckBox.Checked = prefs.CustomShowOverlay;
            customNumericUpDownBiteTimeout.Value = Math.Max(customNumericUpDownBiteTimeout.Minimum, Math.Min(customNumericUpDownBiteTimeout.Maximum, prefs.CustomBiteTimeoutSeconds));

            // Golf preferences
            if (!string.IsNullOrEmpty(prefs.GolfCourse))
            {
                int golfIndex = customGolfFilesComboBox.FindStringExact(prefs.GolfCourse);
                if (golfIndex >= 0) customGolfFilesComboBox.SelectedIndex = golfIndex;
            }
            showGolfOverlayCheckBox.Checked = prefs.ShowGolfOverlay;

            // Doodle preferences
            if (!string.IsNullOrEmpty(prefs.DoodleTrick))
            {
                int trickIndex = doodleTrickComboBox.FindStringExact(prefs.DoodleTrick);
                if (trickIndex >= 0) doodleTrickComboBox.SelectedIndex = trickIndex;
            }
            numberOfDoodleFeedsNumericUpDown.Value = Math.Max(numberOfDoodleFeedsNumericUpDown.Minimum, Math.Min(numberOfDoodleFeedsNumericUpDown.Maximum, prefs.NumberOfFeeds));
            numberOfDoodleScratchesNumericUpDown.Value = Math.Max(numberOfDoodleScratchesNumericUpDown.Minimum, Math.Min(numberOfDoodleScratchesNumericUpDown.Maximum, prefs.NumberOfScratches));
            unlimitedTrainingCheckBox.Checked = prefs.UnlimitedTraining;
            justFeedDoodleCheckBox.Checked = prefs.JustFeedDoodle;
            justScratchDoodleCheckBox.Checked = prefs.JustScratchDoodle;
            showDoodleOverlayCheckBox.Checked = prefs.ShowDoodleOverlay;
            doodleBackgroundModeCheckBox.Checked = prefs.DoodleBackgroundMode;
            numericUpDownMaxTricks.Value = Math.Max(numericUpDownMaxTricks.Minimum, Math.Min(numericUpDownMaxTricks.Maximum, prefs.TrainingCycles));

            // Gardening preferences
            plantingBackgroundModeCheckBox.Checked = prefs.PlantingBackgroundMode;
            waterPlantNumericUpDown.Value = Math.Max(waterPlantNumericUpDown.Minimum, Math.Min(waterPlantNumericUpDown.Maximum, prefs.WaterPlantCount));
            if (!string.IsNullOrEmpty(prefs.FlowerBeanAmount))
            {
                // Convert old "X Bean Plant" format to new "X Bean(s)" format for the dropdown
                string beanAmount = prefs.FlowerBeanAmount;
                int beanIndex = -1;
                for (int i = 0; i < beanCountComboBox.Items.Count; i++)
                {
                    string item = beanCountComboBox.Items[i].ToString();
                    if (beanAmount.StartsWith(item.Split(' ')[0]))
                    {
                        beanIndex = i;
                        break;
                    }
                }
                if (beanIndex >= 0) beanCountComboBox.SelectedIndex = beanIndex;
            }
            if (!string.IsNullOrEmpty(prefs.SelectedFlower))
            {
                int flowerIndex = flowerComboBox.FindStringExact(prefs.SelectedFlower);
                if (flowerIndex >= 0) flowerComboBox.SelectedIndex = flowerIndex;
            }
            if (!string.IsNullOrEmpty(prefs.CustomGardeningFile))
            {
                int gardenIndex = customGardeningFilesComboBox.FindStringExact(prefs.CustomGardeningFile);
                if (gardenIndex >= 0) customGardeningFilesComboBox.SelectedIndex = gardenIndex;
            }

            // Misc preferences
            keepOnTopCheckBox.Checked = prefs.KeepProgramOnTop;
            numericUpDownAwakeMinutes.Value = Math.Max(numericUpDownAwakeMinutes.Minimum, Math.Min(numericUpDownAwakeMinutes.Maximum, prefs.KeepToonAwakeMinutes));

            // Game control bindings — apply saved key bindings to the input layer.
            Models.GameControls.LoadFrom(prefs);
            UpdateGolfInstructionsLabel();

            // Global stop/pause hotkeys — apply saved bindings, then reflect them in the UI hints.
            Models.Hotkeys.LoadFrom(prefs);
            UpdateShortcutLabels();
        }

        /// <summary>
        /// Updates the on-screen "Keyboard Shortcuts" hint labels to reflect the currently
        /// configured stop/pause hotkeys (so they stay correct after the user rebinds them).
        /// </summary>
        private void UpdateShortcutLabels()
        {
            string pause = Models.Hotkeys.GetDisplayName(Models.Hotkeys.Pause);
            string stop = Models.Hotkeys.GetDisplayName(Models.Hotkeys.Stop);
            string stopKeys = Models.Hotkeys.AllowEscToStop ? $"{stop} or Esc" : stop;

            shortcutsLabel.Text = $"{pause,-10} Pause / Resume\r\n{stopKeys,-10} Stop task";
            fishingShortcutsLabel.Text = $"{pause}  Pause / Resume\n{stopKeys}  Stop";
            customFishingShortcutsLabel.Text = fishingShortcutsLabel.Text;
            gardeningShortcutsLabel.Text = $"{stopKeys}  Stop gardening";
            golfShortcutsLabel.Text = $"{stopKeys}  Stop";
            doodleShortcutsLabel.Text = $"{stopKeys}  Stop";
            awakeShortcutsLabel.Text = $"{stopKeys}  Stop keeping awake";
            labelKeyboardShortcuts.Text =
                $"{pause} - Pause/Resume fishing\n" +
                $"{stopKeys} - Stop current task\n" +
                "Works while the game has focus.";
        }

        /// <summary>
        /// Saves current UI values to user preferences.
        /// </summary>
        private bool SaveUserPreferences()
        {
            var prefs = UserPreferences.Instance;

            // Fishing preferences
            prefs.FishingLocation = fishingLocationscomboBox.SelectedItem?.ToString() ?? "";
            prefs.NumberOfCasts = (int)numericUpDownCasts.Value;
            prefs.NumberOfSells = (int)numericUpDownSells.Value;
            prefs.BiteTimeoutSeconds = (int)numericUpDownBiteTimeout.Value;
            prefs.RandomVariance = randomFishingCheckBox.Checked;
            prefs.AutoDetectFish = autoDetectFishCheckBox.Checked;
            prefs.WaitForFishBeforeCasting = waitForFishCheckBox.Checked;
            prefs.MaxFishWaitSeconds = (int)numericUpDownWaitAttempts.Value;
            prefs.ShowFishingOverlay = showOverlayCheckBox.Checked;
            prefs.QuickCasting = quickCastingCheckBox.Checked;
            prefs.BackgroundMode = backgroundModeCheckBox.Checked;

            // Custom Fishing preferences
            prefs.CustomFishingFile = SelectedFishingRoute?.FileName ?? "";
            prefs.CustomFishingCasts = (int)numericUpDownCustomCasts.Value;
            prefs.CustomFishingSells = (int)numericUpDownCustomSells.Value;
            prefs.CustomAutoDetectFish = customAutoDetectFishCheckBox.Checked;
            prefs.CustomWaitForFish = customWaitForFishCheckBox.Checked;
            prefs.CustomMaxFishWaitSeconds = (int)customNumericUpDownWait.Value;
            prefs.CustomShowOverlay = customShowOverlayCheckBox.Checked;
            prefs.CustomBiteTimeoutSeconds = (int)customNumericUpDownBiteTimeout.Value;

            // Golf preferences
            prefs.GolfCourse = customGolfFilesComboBox.SelectedItem?.ToString() ?? "";
            prefs.ShowGolfOverlay = showGolfOverlayCheckBox.Checked;

            // Doodle preferences
            prefs.DoodleTrick = doodleTrickComboBox.SelectedItem?.ToString() ?? "None";
            prefs.NumberOfFeeds = (int)numberOfDoodleFeedsNumericUpDown.Value;
            prefs.NumberOfScratches = (int)numberOfDoodleScratchesNumericUpDown.Value;
            prefs.UnlimitedTraining = unlimitedTrainingCheckBox.Checked;
            prefs.JustFeedDoodle = justFeedDoodleCheckBox.Checked;
            prefs.JustScratchDoodle = justScratchDoodleCheckBox.Checked;
            prefs.ShowDoodleOverlay = showDoodleOverlayCheckBox.Checked;
            prefs.DoodleBackgroundMode = doodleBackgroundModeCheckBox.Checked;
            prefs.TrainingCycles = (int)numericUpDownMaxTricks.Value;

            // Gardening preferences
            prefs.PlantingBackgroundMode = plantingBackgroundModeCheckBox.Checked;
            prefs.WaterPlantCount = (int)waterPlantNumericUpDown.Value;
            prefs.FlowerBeanAmount = beanCountComboBox.SelectedItem?.ToString() ?? "";
            prefs.SelectedFlower = flowerComboBox.SelectedItem?.ToString() ?? "";
            prefs.CustomGardeningFile = customGardeningFilesComboBox.SelectedItem?.ToString() ?? "";

            // Misc preferences
            prefs.KeepProgramOnTop = keepOnTopCheckBox.Checked;
            prefs.KeepToonAwakeMinutes = (int)numericUpDownAwakeMinutes.Value;

            // Game control bindings — persist the current key bindings.
            Models.GameControls.SaveTo(prefs);

            // Global stop/pause hotkeys — persist the current bindings.
            Models.Hotkeys.SaveTo(prefs);

            return prefs.Save();
        }

        /// <summary>
        /// Global keyboard shortcut handler.
        /// Press the configured stop hotkey (default F12, plus Esc when enabled) to stop tasks.
        /// </summary>
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Configured stop hotkey stops fishing and other active tasks
            if (Models.Hotkeys.IsStop(e.KeyCode))
            {
                StopAllActiveTasks($"Bot window key: {Models.Hotkeys.GetDisplayName(e.KeyCode)}");
                e.Handled = true;
            }
        }

        /// <summary>
        /// Stops all active tasks (fishing, training, etc.) by cancelling the token.
        /// </summary>
        private void StopAllActiveTasks(
            [System.Runtime.CompilerServices.CallerMemberName] string source = null)
        {
            if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
            {
                _cancellationReason = source;
                var foreground = GetForegroundWindow();
                string focus = foreground == Handle ? "bot" :
                    foreground != IntPtr.Zero && foreground == CoreFunctionality.FindToontownWindow() ? "game" : "other window";
                Logger.Info("Input", $"Cancellation requested: {source}; focus={focus}; " +
                    $"background={CoreFunctionality.UseBackgroundInput}; fishing={_fishingSessionActive}; " +
                    $"simulated-key guard={FishingStrategyBase.IsSimulatedKeyPress}");
                _cancellationTokenSource.Cancel();
            }
        }


        /// <summary>
        /// Global keyboard hook handler - works even when game has focus.
        /// </summary>
        private void GlobalKeyboardHook_KeyPressed(object sender, Keys key)
        {
            if (Models.Hotkeys.IsStop(key))
            {
                // Ignore simulated key presses (e.g., from StraightenToonAsync sending ESC to cancel a cast)
                if (FishingStrategyBase.IsSimulatedKeyPress)
                {
                    System.Diagnostics.Debug.WriteLine("[MainForm] Ignoring simulated ESC key press");
                    return;
                }

                // Only swallow the key (so it doesn't reach the game/other apps) when there is
                // actually a task to stop. Otherwise a stop key rebound to a normal character
                // would be eaten globally even while the bot is idle.
                bool taskActive = _automationSessions.ActiveName != null &&
                    _cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested;
                if (!taskActive)
                {
                    return;
                }

                _globalKeyboardHook.SuppressKey = true;
                string source = $"Global stop key: {Models.Hotkeys.GetDisplayName(key)}; " +
                    $"injected={_globalKeyboardHook.CurrentKeyIsInjected}";

                // Stop all active tasks — catch blocks in start handlers show the feedback
                if (this.InvokeRequired)
                {
                    var requestedSession = _cancellationTokenSource;
                    this.BeginInvoke(new Action(() =>
                    {
                        if (ReferenceEquals(requestedSession, _cancellationTokenSource))
                            StopAllActiveTasks(source);
                    }));
                }
                else
                {
                    StopAllActiveTasks(source);
                }
            }
            else if (Models.Hotkeys.IsPause(key) && _fishingSessionActive)
            {
                // Toggle pause for fishing
                FishingStrategyBase.TogglePause();
            }
        }

        /// <summary>
        /// Clean up global keyboard hook when form closes.
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _globalKeyboardHook?.Dispose();
            GameGraphicsCapture.Stop();

            // Save user preferences on close
            SaveUserPreferences();

            // Shutdown logger
            Logger.Instance.Shutdown();
        }

        public void LoadCustomActions(string actionType, ComboBox comboBox)
        {
            string[] files = (string[])CoreFunctionality.ManageCustomActionsFolder(actionType, true);

            // Clear the items from the ComboBox passed as a parameter.
            comboBox.Items.Clear();

            if (actionType == "Fishing")
            {
                comboBox.Items.AddRange(CustomFishingActionFileManager.GetRouteListItems(files).ToArray());
                return;
            }

            // Iterate through the files, adding them to the ComboBox if they are JSON files.
            foreach (string file in files)
            {
                // Check if the file extension is .json
                if (Path.GetExtension(file).Equals(".json", StringComparison.OrdinalIgnoreCase))
                {
                    // Add the file name without the .json extension to the ComboBox
                    comboBox.Items.Add(Path.GetFileNameWithoutExtension(file));
                }
            }
        }
    }
}
