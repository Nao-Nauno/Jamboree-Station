using Robust.Shared.Configuration;

namespace Content.Shared._Jamboree.CCVar;

/// <summary>
/// Jamboree specific cvars.
/// </summary>
[CVarDefs]

public sealed class JamboreeCVars
{
    /// <summary>
    /// Telecommunication machines heat up and carry traffic and need working processors.
    /// Inspired by Yogstation.
    /// Currently disabled until fuller implementation.
    /// We use cvar jamboree.telecoms_simulation true to toggle it back ON in game for testing.
    /// </summary>
    public static readonly CVarDef<bool> TelecomsSimulation = CVarDef.Create("jamboree.telecoms_simulation", false, CVar.SERVERONLY);
}
