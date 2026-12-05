// SPDX-FileCopyrightText: 2026 nao-nauno <desk.nao@gmail.com>
//
// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Server._Jamboree.Telecomms;

/// <summary>
/// This is a telecomms machine that heats its room and which carries traffic.
/// It is ported from Yogstation (code/game/machinery/telecomms/telecomunications.dm, AGPL-3.0).
/// </summary>
[RegisterComponent]
public sealed partial class TelecomsMachineComponent : Component
{
    /// <summary>
    /// This is the traffic that awaits handling. Each radio message the machine carries adds some traffic.
    /// </summary>
    [ViewVariables]
    public float Traffic;

    /// <summary>
    /// This is how much traffic the machine handles / second at full efficiency.
    /// </summary>
    [DataField]
    public float NetSpeed = 2f;

    /// <summary>
    /// When it is about that much traffic waiting to be handled, messages become garbled.
    /// </summary>
    [DataField]
    public float MaxTraffic = 20f;

    /// <summary>
    /// How much traffic is added per radio message plus per character.
    /// </summary>
    [DataField]
    public float TrafficPerMessage = 1f;

    [DataField]
    public float TrafficPerCharacter = 0.02f;

    /// <summary>
    /// Heat in terms of watts that the machine emits while powered even when nobody talks on the frequencies.
    /// </summary>
    [DataField]
    public float IdleHeat = 1000f;

    [DataField]
    public float HeatPerTraffic = 2500f;

    //TODO

    [DataField]
    public float OptimalTemperature = 293.15f;

    [DataField]
    public float MaxTemperature = 393.15f;

    [DataField]
    public float Efficiency = 1f;
}
