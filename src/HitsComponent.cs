using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using LiveSplit.Model;
using LiveSplit.UI;
using LiveSplit.UI.Components;

namespace LiveSplit.AutoHitCounter;

/// <summary>
/// Layout rows fed by AutoHitCounter, each optional: "Hits 2 / 5" (this split / this run), "Split Hits 2" and
/// "Total Hits 5".
/// </summary>
/// <remarks>
/// It also sets the custom variables "Hits" and "Total Hits", so Text components (or a future Custom Variable
/// column of the Splits component) can show them too.
/// </remarks>
public sealed class HitsComponent : IComponent
{
    public const string HitsVariable = "Hits";
    public const string TotalHitsVariable = "Total Hits";

    private readonly InfoTextComponent[] _rows =
        HitsSettings.Rows.Select(_ => new InfoTextComponent("", "–")).ToArray();

    private readonly HitsSettings _settings = new();
    private readonly HitCounterClient _client;
    private readonly Splitter _splitter = new();
    private HitsSettingsControl _settingsControl;
    private (int Split, int Run)? _shown;

    public HitsComponent(LiveSplitState state, int port = 16200)
    {
        _client = new HitCounterClient(port);
    }

    public string ComponentName => "AutoHitCounter Hits";

    private IEnumerable<InfoTextComponent> Visible =>
        HitsSettings.Rows.Where(r => _settings.Show[(int)r]).Select(r => _rows[(int)r]);

    public float HorizontalWidth => Visible.Sum(r => r.HorizontalWidth);
    public float MinimumHeight => Visible.Select(r => r.MinimumHeight).DefaultIfEmpty(0).Max();
    public float VerticalHeight => Visible.Sum(r => r.VerticalHeight);
    public float MinimumWidth => Visible.Select(r => r.MinimumWidth).DefaultIfEmpty(0).Max();
    public float PaddingTop => Visible.FirstOrDefault()?.PaddingTop ?? 0;
    public float PaddingBottom => Visible.LastOrDefault()?.PaddingBottom ?? 0;
    public float PaddingLeft => Visible.FirstOrDefault()?.PaddingLeft ?? 0;
    public float PaddingRight => Visible.LastOrDefault()?.PaddingRight ?? 0;

    public IDictionary<string, Action> ContextMenuControls => null;

    public void Update(IInvalidator invalidator, LiveSplitState state, float width, float height, LayoutMode mode)
    {
        string[] values;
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

            values = [$"{hits.Split} / {hits.Run}", hits.Split.ToString(), hits.Run.ToString()];
        }
        else
        {
            string missing = _client.Connected ? "–" : "no AutoHitCounter";
            values = [missing, missing, missing];
        }

        foreach (HitsRow row in HitsSettings.Rows)
        {
            _rows[(int)row].InformationName = _settings.Labels[(int)row];
            _rows[(int)row].InformationValue = values[(int)row];
        }

        // Each row invalidates its own area, so move the invalidator to where the row is drawn.
        Matrix start = invalidator?.Transform.Clone();
        float offset = 0;
        foreach (InfoTextComponent row in Visible)
        {
            if (invalidator != null)
            {
                Matrix moved = start.Clone();
                if (mode == LayoutMode.Vertical)
                {
                    moved.Translate(0, offset);
                }
                else
                {
                    moved.Translate(offset, 0);
                }

                invalidator.Transform = moved;
            }

            if (mode == LayoutMode.Vertical)
            {
                row.Update(invalidator, state, width, row.VerticalHeight, mode);
                offset += row.VerticalHeight;
            }
            else
            {
                row.Update(invalidator, state, row.HorizontalWidth, height, mode);
                offset += row.HorizontalWidth;
            }
        }

        if (invalidator != null)
        {
            invalidator.Transform = start;
        }
    }

    public void DrawVertical(Graphics g, LiveSplitState state, float width, Region clipRegion)
    {
        Matrix start = g.Transform;
        foreach (InfoTextComponent row in Visible)
        {
            Prepare(row, state);
            row.DrawVertical(g, state, width, clipRegion);
            g.TranslateTransform(0, row.VerticalHeight);
        }

        g.Transform = start;
    }

    public void DrawHorizontal(Graphics g, LiveSplitState state, float height, Region clipRegion)
    {
        Matrix start = g.Transform;
        foreach (InfoTextComponent row in Visible)
        {
            Prepare(row, state);
            row.DrawHorizontal(g, state, height, clipRegion);
            g.TranslateTransform(row.HorizontalWidth, 0);
        }

        g.Transform = start;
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
        _client.Dispose();
        _settingsControl?.Dispose();
        foreach (InfoTextComponent row in _rows)
        {
            row.Dispose();
        }
    }

    private static void Prepare(InfoTextComponent row, LiveSplitState state)
    {
        row.NameLabel.HasShadow = row.ValueLabel.HasShadow = state.LayoutSettings.DropShadows;
        row.NameLabel.ForeColor = state.LayoutSettings.TextColor;
        row.ValueLabel.ForeColor = state.LayoutSettings.TextColor;
    }
}
