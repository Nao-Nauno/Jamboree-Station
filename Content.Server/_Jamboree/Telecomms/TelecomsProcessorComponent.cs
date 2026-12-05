namespace Content.Server._Jamboree.Telecomms;

/// <summary>
/// This is used to decompress and therefore work with radio signals. If there is no working processor, the radio becomes garbled.
/// Port from Yogstation's telecomms processor (code/game/machinery/telecomms/machines/processor.dm, AGPL-3.0)
/// </summary>
[RegisterComponent]
public sealed partial class TelecomsProcessorComponent : Component;
