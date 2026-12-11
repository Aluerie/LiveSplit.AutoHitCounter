using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using LiveSplit.Model;
using LiveSplit.UI;
using LiveSplit.UI.Components;

namespace LiveSplit.AutoHitCounter;

/// <summary>A layout row "Hits: 2 / 5" (this split / this run), fed by AutoHitCounter.</summary>
/// <remarks>
/// It also sets the custom variables "Hits" and "Total Hits", so Text components (or a future Custom Variable
/// column of the Splits component) can show them too.
/// </remarks>
public sealed class HitsComponent : IComponent
{
    public const string HitsVariable = "Hits";
    public const string TotalHitsVariable = "Total Hits";

    private readonly InfoTextComponent _row = new("Hits", "–");
    private readonly HitCounterClient _client;
    private readonly Splitter _splitter = new();
    private readonly LiveSplitState _state;
    private (int Split, int Run)? _shown;

    public HitsComponent(LiveSplitState state, int port = 16200)
    {
        _state = state;
        _client = new HitCounterClient(port);
    }

    public string ComponentName => "AutoHitCounter Hits";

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
        int? total = _client.Total;
        if (total is int t)
        {
            (int Split, int Run) hits = _splitter.Update(state.CurrentSplitIndex, t);
            if (hits != _shown)
            {
                _shown = hits;
                state.Run.Metadata.SetCustomVariable(HitsVariable, hits.Split.ToString());
                state.Run.Metadata.SetCustomVariable(TotalHitsVariable, hits.Run.ToString());
            }

            _row.InformationValue = $"{hits.Split} / {hits.Run}";
        }
        else
        {
            _row.InformationValue = _client.Connected ? "–" : "no AutoHitCounter";
        }

        _row.Update(invalidator, state, width, height, mode);
    }

    public void DrawVertical(Graphics g, LiveSplitState state, float width, Region clipRegion)
    {
        _row.NameLabel.HasShadow = _row.ValueLabel.HasShadow = state.LayoutSettings.DropShadows;
        _row.NameLabel.ForeColor = state.LayoutSettings.TextColor;
        _row.ValueLabel.ForeColor = state.LayoutSettings.TextColor;
        _row.DrawVertical(g, state, width, clipRegion);
    }

    public void DrawHorizontal(Graphics g, LiveSplitState state, float height, Region clipRegion)
    {
        _row.NameLabel.HasShadow = _row.ValueLabel.HasShadow = state.LayoutSettings.DropShadows;
        _row.NameLabel.ForeColor = state.LayoutSettings.TextColor;
        _row.ValueLabel.ForeColor = state.LayoutSettings.TextColor;
        _row.DrawHorizontal(g, state, height, clipRegion);
    }

    public Control GetSettingsControl(LayoutMode mode) => new Label
    {
        Text = "Shows hits from AutoHitCounter: this split / this run.\r\n"
            + "It also sets the custom variables \"Hits\" and \"Total Hits\".\r\n"
            + "AutoHitCounter has to be running; its overlay server is on port 16200.",
        AutoSize = true,
        Padding = new Padding(7),
    };

    public XmlNode GetSettings(XmlDocument document)
    {
        XmlElement settings = document.CreateElement("Settings");
        XmlElement version = document.CreateElement("Version");
        version.InnerText = "1";
        settings.AppendChild(version);
        return settings;
    }

    public void SetSettings(XmlNode settings)
    {
    }

    public void Dispose()
    {
        _client.Dispose();
        _row.Dispose();
    }
}
