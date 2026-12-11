using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using LiveSplit.Model;
using LiveSplit.UI;
using LiveSplit.UI.Components;

namespace LiveSplit.AutoHitCounter;

/// <summary>
/// One layout row fed by AutoHitCounter: "Hits 2 / 5" (this split / this run), "Split Hits 2" or "Total Hits 5",
/// as chosen in its settings. Add it once for every row.
/// </summary>
/// <remarks>
/// Like LiveSplit's own information components, it wraps a single <see cref="InfoTextComponent"/>, so its rows line
/// up with theirs. The custom variables "Hits" and "Total Hits" are set too (<see cref="HitsSource"/>).
/// </remarks>
public sealed class HitsComponent : IComponent
{
    private readonly InfoTextComponent _row = new("Hits", "–");
    private readonly HitsSettings _settings = new();
    private HitsSettingsControl _settingsControl;

    public HitsComponent(LiveSplitState state)
    {
        HitsSource.Acquire();
    }

    public string ComponentName => $"AutoHitCounter {HitsSettings.Describe(_settings.Row).Split(':')[0]}";

    public float HorizontalWidth => _row.HorizontalWidth;
    public float MinimumHeight => _row.MinimumHeight;
    public float VerticalHeight => _row.VerticalHeight;
    public float MinimumWidth => _row.MinimumWidth;
    public float PaddingTop => _row.PaddingTop;
    public float PaddingBottom => _row.PaddingBottom;
    public float PaddingLeft => _row.PaddingLeft;
    public float PaddingRight => _row.PaddingRight;

    public IDictionary<string, Action> ContextMenuControls => null;

    public void Update(IInvalidator invalidator, LiveSplitState state, float width, float height, LayoutMode mode)
    {
        _row.InformationName = _settings.Label;
        _row.InformationValue = HitsSource.Update(state) is (int split, int run)
            ? _settings.Row switch
            {
                HitsRow.Ratio => $"{split} / {run}",
                HitsRow.Split => split.ToString(),
                _ => run.ToString(),
            }
            : HitsSource.Connected ? "–" : "no AutoHitCounter";
        _row.Update(invalidator, state, width, height, mode);
    }

    public void DrawVertical(Graphics g, LiveSplitState state, float width, Region clipRegion)
    {
        Prepare(state);
        _row.DrawVertical(g, state, width, clipRegion);
    }

    public void DrawHorizontal(Graphics g, LiveSplitState state, float height, Region clipRegion)
    {
        Prepare(state);
        _row.DrawHorizontal(g, state, height, clipRegion);
    }

    public Control GetSettingsControl(LayoutMode mode) => _settingsControl ??= new HitsSettingsControl(_settings);

    public XmlNode GetSettings(XmlDocument document) => _settings.Save(document);

    public void SetSettings(XmlNode settings)
    {
        _settings.Load(settings);
        _settingsControl?.Reload();
    }

    public void Dispose()
    {
        HitsSource.Release();
        _settingsControl?.Dispose();
        _row.Dispose();
    }

    private void Prepare(LiveSplitState state)
    {
        _row.NameLabel.HasShadow = _row.ValueLabel.HasShadow = state.LayoutSettings.DropShadows;
        _row.NameLabel.ForeColor = state.LayoutSettings.TextColor;
        _row.ValueLabel.ForeColor = state.LayoutSettings.TextColor;
    }
}
