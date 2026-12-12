using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Rizumu.Services;

/// <summary>
/// Turns Rizumu into the default music player.
///
/// Since Windows 8 an application is not allowed to quietly assign itself a file
/// type - that decision belongs to the user. What an application may do is take
/// the user straight to the place where the decision is made, which is what this
/// does. Two places exist and they are not interchangeable:
///
/// <list type="bullet">
/// <item>Windows 10 still has the classic "Set program associations" dialog,
/// reachable through <c>IApplicationAssociationRegistrationUI</c>. It lists the
/// programs registered under Software\RegisteredApplications and the user ticks
/// the types to hand over.</item>
/// <item>Windows 11 removed that dialog. Calling it there only pops up a note
/// saying "go to Settings &gt; Apps &gt; Default apps", so the application opens
/// that page directly, already filtered to itself.</item>
/// </list>
/// </summary>
[SupportedOSPlatform("windows")]
public static class DefaultAppService
{
    /// <summary>
    /// Name the installer registers the application under. Must match the value
    /// name written to Software\RegisteredApplications, because that is how both
    /// the dialog and the Settings page look the program up.
    /// </summary>
    public const string RegisteredName = "Rizumu";

    /// <summary>Windows 11, the first build without the classic association dialog.</summary>
    private const int FirstWindows11Build = 22000;

    /// <summary>
    /// Opens the place where the user makes Rizumu the default. Returns the
    /// process exit code: 0 when something was opened, 1 when nothing was.
    /// </summary>
    public static int TryRequestDefaultApp()
    {
        if (Environment.OSVersion.Version.Build >= FirstWindows11Build)
        {
            if (OpenDefaultAppsSettings())
            {
                Console.WriteLine($"[DefaultApp] Opened Default apps for {RegisteredName}.");
                return 0;
            }

            return 1;
        }

        try
        {
            var registrationUi = (IApplicationAssociationRegistrationUI)
                new ApplicationAssociationRegistrationUI();

            registrationUi.LaunchAdvancedAssociationUI(RegisteredName);

            Console.WriteLine($"[DefaultApp] Association dialog opened for {RegisteredName}.");

            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DefaultApp] Association dialog unavailable: {ex.Message}");

            return OpenDefaultAppsSettings() ? 0 : 1;
        }
    }

    /// <summary>
    /// ms-settings:defaultapps accepts the name from RegisteredApplications, so
    /// the page opens on Rizumu instead of a list the user has to search.
    /// </summary>
    private static bool OpenDefaultAppsSettings()
    {
        string[] targets =
        [
            $"ms-settings:defaultapps?registeredAppUser={RegisteredName}",
            "ms-settings:defaultapps",
        ];

        foreach (string target in targets)
        {
            try
            {
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DefaultApp] Cannot open {target}: {ex.Message}");
            }
        }

        return false;
    }

    [ComImport]
    [Guid("1f76a169-f994-40ac-8fc8-0959e8874710")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IApplicationAssociationRegistrationUI
    {
        void LaunchAdvancedAssociationUI([MarshalAs(UnmanagedType.LPWStr)] string pszAppRegName);
    }

    [ComImport]
    [Guid("1968106d-f3b5-44cf-890e-116fcb9ecef1")]
    private class ApplicationAssociationRegistrationUI { }
}
