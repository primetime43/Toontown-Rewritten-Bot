using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using ToonTown_Rewritten_Bot.Utilities;

namespace ToonTown_Rewritten_Bot
{
    public partial class MainForm
    {
        #region Settings Tab Event Handlers

        /// <summary>
        /// Refreshes the preferences list display.
        /// </summary>
        private void btnRefreshPreferences_Click(object sender, EventArgs e)
        {
            RefreshPreferencesDisplay();
        }

        /// <summary>
        /// Saves current preferences immediately.
        /// </summary>
        private void btnSavePreferencesNow_Click(object sender, EventArgs e)
        {
            if (!SaveUserPreferences())
            {
                MessageBox.Show($"Could not save preferences to {UserPreferences.PreferencesFilePath}.", "Save Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            RefreshPreferencesDisplay();
            MessageBox.Show("Preferences saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Opens the preferences file in the default editor.
        /// </summary>
        private void btnOpenPreferencesFile_Click(object sender, EventArgs e)
        {
            string filePath = UserPreferences.PreferencesFilePath;

            if (!File.Exists(filePath))
            {
                // Create the file first if it doesn't exist
                SaveUserPreferences();
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open preferences file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Resets all preferences to default values.
        /// </summary>
        private void btnResetPreferences_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to reset all preferences to default values?\n\nThis cannot be undone.",
                "Reset Preferences",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                UserPreferences.Instance.ResetToDefaults();
                LoadUserPreferences();
                RefreshPreferencesDisplay();
                MessageBox.Show("Preferences have been reset to defaults.", "Reset Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Opens the Game Controls dialog so the user can match the bot's keys to their TTR bindings.
        /// </summary>
        private void btnGameControls_Click(object sender, EventArgs e)
        {
            using (var form = new Views.GameControlsForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshPreferencesDisplay();
                    UpdateGolfInstructionsLabel();
                }
            }
        }

        /// <summary>
        /// Opens the Hotkeys dialog so the user can rebind the global stop/pause keys.
        /// </summary>
        private void btnHotkeys_Click(object sender, EventArgs e)
        {
            using (var form = new Views.HotkeysForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    // Reflect the new bindings in the on-screen shortcut hints and the list.
                    UpdateShortcutLabels();
                    RefreshPreferencesDisplay();
                }
            }
        }

        /// <summary>
        /// Refreshes the preferences list box with current saved values.
        /// </summary>
        private void RefreshPreferencesDisplay()
        {
            preferencesListBox.Items.Clear();

            var prefs = UserPreferences.Instance;

            preferencesListBox.Items.Add($"Game: {GameProfile.DisplayName}");
            preferencesListBox.Items.Add("");

            preferencesListBox.Items.Add("═══════ FISHING ═══════");
            preferencesListBox.Items.Add($"  Location: {(string.IsNullOrEmpty(prefs.FishingLocation) ? "(not set)" : prefs.FishingLocation)}");
            preferencesListBox.Items.Add($"  Number of Casts: {prefs.NumberOfCasts}");
            preferencesListBox.Items.Add($"  Number of Sells: {prefs.NumberOfSells}");
            preferencesListBox.Items.Add($"  Catch timeout after casting: {prefs.BiteTimeoutSeconds} seconds");
            preferencesListBox.Items.Add($"  Random Variance: {(prefs.RandomVariance ? "Yes" : "No")}");
            preferencesListBox.Items.Add($"  Auto Detect Fish: {(prefs.AutoDetectFish ? "Yes" : "No")}");
            preferencesListBox.Items.Add($"  Wait for shadow before casting: {(prefs.WaitForFishBeforeCasting ? $"Yes ({prefs.MaxFishWaitSeconds}s)" : "No")}");
            preferencesListBox.Items.Add($"  Quick Casting: {(prefs.QuickCasting ? "Yes" : "No")}");
            preferencesListBox.Items.Add($"  Background Mode: {(prefs.BackgroundMode ? "Yes" : "No")}");

            preferencesListBox.Items.Add("");
            preferencesListBox.Items.Add("═══════ CUSTOM FISHING ═══════");
            preferencesListBox.Items.Add($"  Action File: {(string.IsNullOrEmpty(prefs.CustomFishingFile) ? "(not set)" : prefs.CustomFishingFile)}");
            preferencesListBox.Items.Add($"  Number of Casts: {prefs.CustomFishingCasts}");
            preferencesListBox.Items.Add($"  Number of Sells: {prefs.CustomFishingSells}");
            preferencesListBox.Items.Add($"  Catch timeout after casting: {prefs.CustomBiteTimeoutSeconds} seconds");
            preferencesListBox.Items.Add($"  Auto Detect Fish: {(prefs.CustomAutoDetectFish ? "Yes" : "No")}");
            preferencesListBox.Items.Add($"  Wait for shadow before casting: {(prefs.CustomWaitForFish ? $"Yes ({prefs.CustomMaxFishWaitSeconds}s)" : "No")}");
            preferencesListBox.Items.Add($"  Show Overlay: {(prefs.CustomShowOverlay ? "Yes" : "No")}");

            preferencesListBox.Items.Add("");
            preferencesListBox.Items.Add("═══════ GOLF ═══════");
            preferencesListBox.Items.Add($"  Course: {(string.IsNullOrEmpty(prefs.GolfCourse) ? "(not set)" : prefs.GolfCourse)}");
            preferencesListBox.Items.Add($"  Show Overlay: {(prefs.ShowGolfOverlay ? "Yes" : "No")}");

            preferencesListBox.Items.Add("");
            preferencesListBox.Items.Add("═══════ DOODLES ═══════");
            preferencesListBox.Items.Add($"  Trick: {prefs.DoodleTrick}");
            preferencesListBox.Items.Add($"  Feeds: {prefs.NumberOfFeeds}");
            preferencesListBox.Items.Add($"  Scratches: {prefs.NumberOfScratches}");
            preferencesListBox.Items.Add($"  Background Mode: {(prefs.DoodleBackgroundMode ? "Yes" : "No")}");

            preferencesListBox.Items.Add("");
            preferencesListBox.Items.Add("═══════ GARDENING ═══════");
            preferencesListBox.Items.Add($"  Bean Count: {(string.IsNullOrEmpty(prefs.FlowerBeanAmount) ? "(not set)" : prefs.FlowerBeanAmount)}");
            preferencesListBox.Items.Add($"  Selected Flower: {(string.IsNullOrEmpty(prefs.SelectedFlower) ? "(not set)" : prefs.SelectedFlower)}");
            preferencesListBox.Items.Add($"  Water Count: {prefs.WaterPlantCount}");
            preferencesListBox.Items.Add($"  Planting Background Mode: {(prefs.PlantingBackgroundMode ? "Yes" : "No")}");
            preferencesListBox.Items.Add($"  Custom File: {(string.IsNullOrEmpty(prefs.CustomGardeningFile) ? "(not set)" : prefs.CustomGardeningFile)}");

            preferencesListBox.Items.Add("");
            preferencesListBox.Items.Add("═══════ GAME CONTROLS ═══════");
            preferencesListBox.Items.Add($"  Forward/Up: {Models.GameControls.GetDisplayName(Models.GameControls.Forward)}");
            preferencesListBox.Items.Add($"  Reverse/Down: {Models.GameControls.GetDisplayName(Models.GameControls.Reverse)}");
            preferencesListBox.Items.Add($"  Left: {Models.GameControls.GetDisplayName(Models.GameControls.Left)}");
            preferencesListBox.Items.Add($"  Right: {Models.GameControls.GetDisplayName(Models.GameControls.Right)}");
            preferencesListBox.Items.Add($"  Jump: {Models.GameControls.GetDisplayName(Models.GameControls.Jump)}");

            preferencesListBox.Items.Add("");
            preferencesListBox.Items.Add("═══════ HOTKEYS ═══════");
            preferencesListBox.Items.Add($"  Stop: {Models.Hotkeys.GetDisplayName(Models.Hotkeys.Stop)}");
            preferencesListBox.Items.Add($"  Pause/Resume: {Models.Hotkeys.GetDisplayName(Models.Hotkeys.Pause)}");
            preferencesListBox.Items.Add($"  Esc also stops: {(Models.Hotkeys.AllowEscToStop ? "Yes" : "No")}");

            preferencesListBox.Items.Add("");
            preferencesListBox.Items.Add("═══════ MISC ═══════");
            preferencesListBox.Items.Add($"  Keep On Top: {(prefs.KeepProgramOnTop ? "Yes" : "No")}");
            preferencesListBox.Items.Add($"  Keep Awake Minutes: {prefs.KeepToonAwakeMinutes}");
        }

        #endregion
    }
}
