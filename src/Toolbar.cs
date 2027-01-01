using KSP.UI.Screens;
using UnityEngine;

public sealed partial class RVJet
{
    // Only a single active command source may own the stock launcher entry.
    static RVJet toolbarOwner;
    ApplicationLauncher launcher;
    ApplicationLauncherButton toolbarButton;
    Texture2D aircraftIcon;
    bool toolbarRegistered;

    void SetupUI()
    {
        if (toolbarRegistered || !HighLogic.LoadedSceneIsFlight) return;
        toolbarRegistered = true;
        GameEvents.onVesselChange.Add(ToolbarVesselChanged);
        GameEvents.onGUIApplicationLauncherReady.Add(SyncToolbar);
        GameEvents.onGUIApplicationLauncherUnreadifying.Add(ToolbarLeaving);
        GameEvents.onGUIApplicationLauncherDestroyed.Add(DropToolbar);
        SyncToolbar();
    }

    void CleanupUI()
    {
        if (!toolbarRegistered) return;
        toolbarRegistered = false;
        GameEvents.onVesselChange.Remove(ToolbarVesselChanged);
        GameEvents.onGUIApplicationLauncherReady.Remove(SyncToolbar);
        GameEvents.onGUIApplicationLauncherUnreadifying.Remove(ToolbarLeaving);
        GameEvents.onGUIApplicationLauncherDestroyed.Remove(DropToolbar);
        DropToolbar();
    }

    void ToolbarLeaving(GameScenes destination) => DropToolbar();

    void ToolbarVesselChanged(Vessel active)
    {
        if (vessel != active) DropToolbar();
        // FlightGlobals may still hold the old vessel during the event.
        // SyncToolbar checks it again on the next GUI pass.
    }

    bool OwnsActiveCommand()=>!MapView.MapIsEnabled&&OwnsFlightCommand();
    bool OwnsFlightCommand()
    {
        if (!HighLogic.LoadedSceneIsFlight || !part || !vessel ||
            vessel != FlightGlobals.ActiveVessel) return false;
        Part reference = vessel.GetReferenceTransformPart();
        return reference == part || (vessel.rootPart == part &&
            (!reference || !reference.FindModuleImplementing<RVJet>()));
    }

    void OpenFromToolbar() => panel = OwnsActiveCommand();
    void CloseFromToolbar() => panel = false;

    void SyncToolbar()
    {
        if (!toolbarRegistered) return;
        if (!OwnsActiveCommand() || !ApplicationLauncher.Ready)
        {
            if (toolbarOwner == this || panel) DropToolbar();
            return;
        }
        var current = ApplicationLauncher.Instance;
        if (!current) return;
        if (toolbarOwner && toolbarOwner != this) toolbarOwner.DropToolbar();
        if (launcher && launcher != current) DropToolbar();
        if (!toolbarButton)
        {
            toolbarOwner = this;
            launcher = current;
            if (!aircraftIcon) aircraftIcon = CreateAircraftIcon();
            toolbarButton = current.AddModApplication(OpenFromToolbar, CloseFromToolbar,
                null, null, null, null, ApplicationLauncher.AppScenes.FLIGHT, aircraftIcon);
        }
        if (!toolbarButton || !toolbarButton.toggleButton || toolbarButton.toggleButton.Value == panel) return;
        // Do not call the stock click delegate again when the window was closed
        // via its own button, or opened from the part action window.
        if (panel) toolbarButton.SetTrue(false);
        else toolbarButton.SetFalse(false);
    }

    void DropToolbar()
    {
        panel = false;
        if (ReferenceEquals(toolbarOwner, this)) toolbarOwner = null;
        var oldButton = toolbarButton;
        var oldLauncher = launcher;
        toolbarButton = null;
        launcher = null;
        if (oldButton && oldLauncher) oldLauncher.RemoveModApplication(oldButton);
        if (aircraftIcon) Destroy(aircraftIcon);
        aircraftIcon = null;
    }

    // Supersampled planform with swept wings, two nacelles and a cyan tail.
    static Texture2D CreateAircraftIcon()
    {
        const int size = 38;
        var icon = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "ReVehicles flight deck",
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            int white = 0, teal = 0;
            for (int i = 0; i < 4; i++)
            for (int j = 0; j < 4; j++)
            {
                float u = Mathf.Abs(x + (i + .5f) / 4 - 19);
                float v = y + (j + .5f) / 4;
                bool body = u < 2.15f && v > 2 + 4 * u && v < 36 - .94f * u * u;
                bool wing = u < 17 && v < 24 - .56f * u && v > 17 - .26f * u;
                bool enginePod = Mathf.Abs(u - 6) < 1.25f && v > 17 && v < 23;
                bool tail = u < 7 && v > 4 - .14f * u && v < 10 - .67f * u;
                if (tail || (body && v < 10) || enginePod) teal++;
                else if (body || wing) white++;
            }
            int n = white + teal;
            if (n == 0) continue;
            pixels[y * size + x] = new Color32((byte)((white * 242 + teal * 32) / n),
                (byte)((white * 248 + teal * 223) / n), (byte)((white * 255 + teal * 201) / n),
                (byte)((255 * n + 8) / 16));
        }
        icon.SetPixels32(pixels);
        icon.Apply(false, true);
        return icon;
    }
}
