using Content.Shared.Emp;

namespace Content.Server._Jamboree.Telecomms;

public sealed class TelecomsSimulationSystem : EntitySystem
{
    [Dependency]


    public bool Enabled { get; private set; }

    public override void Initialize()
    {
        base.Initialize();

        Subs.CVar(_cfg, JamboreeCVars.TelecomsSimulation, value => Enabled = value, true);

        SubscribeLocalEvent<TelecomsProcessorComponent, EmpPulseEvent>(OnProcessorEmp);
    }

    // jamboree.telecoms_simulation

    private void OnProcessorEmp(Entity<TelecomsProcessorComponent> ent, ref EmpPulseEvent args)
    {
        args.Affected = true;
        args.Disabled = true;
    }
}
