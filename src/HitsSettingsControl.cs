using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LiveSplit.AutoHitCounter;

/// <summary>The component's page in the layout editor: which row it shows, and the row's name.</summary>
/// <remarks>
/// A fixed size and fixed positions, like LiveSplit's own settings pages: the layout editor doesn't give an
/// auto-sized control any width.
/// </remarks>
public sealed class HitsSettingsControl : UserControl
{
    private const int Edge = 7;
    private const int FieldLeft = 70;
    private const int FieldWidth = 250;

    private readonly HitsSettings _settings;

    private readonly ComboBox _row = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Location = new Point(FieldLeft, 10),
        Width = FieldWidth,
    };

    private readonly TextBox _label = new() { Location = new Point(FieldLeft, 40), Width = FieldWidth };
    private bool _loading;

    public HitsSettingsControl(HitsSettings settings)
    {
        _settings = settings;
        SuspendLayout();
        Size = new Size(476, 165);

        _row.Items.AddRange(HitsSettings.Rows.Select(r => (object)HitsSettings.Describe(r)).ToArray());
        _row.SelectedIndexChanged += (_, _) => RowChanged();
        _label.TextChanged += (_, _) =>
        {
            if (!_loading)
            {
                _settings.Label = _label.Text;
            }
        };

        Controls.Add(new Label { Text = "Row:", AutoSize = true, Location = new Point(Edge, 13) });
        Controls.Add(_row);
        Controls.Add(new Label { Text = "Name:", AutoSize = true, Location = new Point(Edge, 43) });
        Controls.Add(_label);
        Controls.Add(new Label
        {
            Text = "Add this component once for every row you want; they all share one count. "
                + "Hits come from AutoHitCounter's overlay server on port 16200. "
                + "The component also sets the custom variables \"Hits\" and \"Total Hits\". "
                + "The finished run with the fewest hits is the hits PB, kept in the splits as the variable "
                + "\"Hits PB\", and every attempt's hits go to a .hits.jsonl file next to the splits.",
            Location = new Point(Edge, 78),
            Size = new Size(476 - 2 * Edge, 80),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        });

        // Designed at 96 DPI with an 8.25 pt font, like LiveSplit's own pages, which scale the same way.
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        ResumeLayout(false);
        Reload();
    }

    /// <summary>Show the settings again after LiveSplit loaded new ones.</summary>
    public void Reload()
    {
        _loading = true;
        _row.SelectedIndex = (int)_settings.Row;
        _label.Text = _settings.Label;
        _loading = false;
    }

    /// <summary>A name still at the old row's default follows the new row; one typed by hand stays.</summary>
    private void RowChanged()
    {
        if (_loading)
        {
            return;
        }

        var row = (HitsRow)_row.SelectedIndex;
        if (_settings.Label == HitsSettings.DefaultLabel(_settings.Row))
        {
            _settings.Label = HitsSettings.DefaultLabel(row);
            _loading = true;
            _label.Text = _settings.Label;
            _loading = false;
        }

        _settings.Row = row;
    }
}
