using System;
using LiveSplit.AutoHitCounter;
using LiveSplit.Model;
using LiveSplit.UI.Components;

[assembly: ComponentFactory(typeof(HitsFactory))]

namespace LiveSplit.AutoHitCounter;

/// <summary>How LiveSplit finds the component: it lists it under Information in the layout editor.</summary>
public sealed class HitsFactory : IComponentFactory
{
    public string ComponentName => "AutoHitCounter Hits";

    public string Description => "Hits per split and per run, counted by AutoHitCounter.";

    public ComponentCategory Category => ComponentCategory.Information;

    public IComponent Create(LiveSplitState state) => new HitsComponent(state);

    // LiveSplit's own updater: not used, the component is installed by hand.
    public string UpdateName => ComponentName;

    public string XMLURL => "";

    public string UpdateURL => "";

    public Version Version => typeof(HitsFactory).Assembly.GetName().Version;
}
