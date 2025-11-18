using System.Windows;
using Squirrel;
using Squirrel.Sources;

namespace PiPCrunchy.Services;

/// <summary>
/// Handles automatic application updates via Clowd.Squirrel
/// Checks GitHub Releases for new versions and manages update installation
/// </summary>
public class UpdateService
{
    private const string GitHubRepoUrl = "https://github.com/zanzikahn/PiPStream";

    /// <summary>
    /// Check for updates on app startup (silent, background check)
    /// </summary>
    public static async Task CheckForUpdatesAsync(bool silent = true)
    {
        try
        {
            using var mgr = new UpdateManager(new GithubSource(GitHubRepoUrl, null, false));

            // Check if update is available
            var updateInfo = await mgr.CheckForUpdate();

            if (updateInfo != null && updateInfo.ReleasesToApply.Count > 0)
            {
                var latestVersion = updateInfo.FutureReleaseEntry.Version;
                var currentVersion = updateInfo.CurrentlyInstalledVersion?.Version;

                if (!silent)
                {
                    // Show update prompt to user
                    var result = MessageBox.Show(
                        $"A new version of PiPStream is available!\n\n" +
                        $"Current Version: {currentVersion}\n" +
                        $"New Version: {latestVersion}\n\n" +
                        $"Would you like to download and install the update now?\n" +
                        $"The app will restart after updating.",
                        "Update Available",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Information
                    );

                    if (result == MessageBoxResult.Yes)
                    {
                        await DownloadAndApplyUpdatesAsync(mgr);
                    }
                }
                else
                {
                    // Silent background download
                    await DownloadAndApplyUpdatesAsync(mgr, silent: true);
                }
            }
            else if (!silent)
            {
                MessageBox.Show(
                    "You are running the latest version of PiPStream!",
                    "Up to Date",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
        }
        catch (Exception ex)
        {
            // Silently fail on update check errors (don't bother user)
            System.Diagnostics.Debug.WriteLine($"Update check failed: {ex.Message}");

            if (!silent)
            {
                MessageBox.Show(
                    $"Unable to check for updates: {ex.Message}\n\n" +
                    $"Please check your internet connection or try again later.",
                    "Update Check Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
            }
        }
    }

    /// <summary>
    /// Download and apply updates
    /// </summary>
    private static async Task DownloadAndApplyUpdatesAsync(UpdateManager mgr, bool silent = false)
    {
        try
        {
            // Download updates in background
            await mgr.UpdateApp();

            if (!silent)
            {
                MessageBox.Show(
                    "Update downloaded successfully!\n\n" +
                    "PiPStream will now restart to apply the update.",
                    "Update Ready",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                // Restart app to apply update
                UpdateManager.RestartApp();
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                MessageBox.Show(
                    $"Failed to download update: {ex.Message}\n\n" +
                    $"Please try again later or download manually from GitHub.",
                    "Update Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
    }

    /// <summary>
    /// Install app shortcuts and integrations (called after first install)
    /// </summary>
    public static void OnAppInstall(SemanticVersion version, IAppTools tools)
    {
        // Create desktop and start menu shortcuts
        tools.CreateShortcutForThisExe(ShortcutLocation.StartMenu | ShortcutLocation.Desktop);
    }

    /// <summary>
    /// Cleanup shortcuts (called on uninstall)
    /// </summary>
    public static void OnAppUninstall(SemanticVersion version, IAppTools tools)
    {
        // Remove all shortcuts
        tools.RemoveShortcutForThisExe(ShortcutLocation.StartMenu | ShortcutLocation.Desktop);
    }

    /// <summary>
    /// Called when app is updated to a new version
    /// </summary>
    public static void OnAppUpdate(SemanticVersion version, IAppTools tools)
    {
        // Update shortcuts to latest version
        tools.CreateShortcutForThisExe(ShortcutLocation.StartMenu | ShortcutLocation.Desktop);
    }
}
