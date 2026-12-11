using System.Linq;
using System.Windows.Forms;

namespace LiveSplit.AutoHitCounter;

/// <summary>The component's page in the layout editor: which row it shows, and the row's name.</summary>
public sealed class HitsSettingsControl : UserControl
{
    private readonly HitsSettings _settings;
    private readonly ComboBox _row = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly TextBox _label = new() { Dock = DockStyle.Fill };
    private bool _loading;

    public HitsSettingsControl(HitsSettings settings)
    {
        _settings = settings;
        _row.Items.AddRange(HitsSettings.Rows.Select(r => (object)HitsSettings.Describe(r)).ToArray());
        _row.SelectedIndexChanged += (_, _) => RowChanged();
        _label.TextChanged += (_, _) =>
        {
            if (!_loading)
            {
                _settings.Label = _label.Text;
            }
        };

        var table = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Dock = DockStyle.Top, Padding = new Padding(7) };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.Controls.Add(new Label { Text = "Row:", AutoSize = true, Anchor = AnchorStyles.Left });
        table.Controls.Add(_row);
        table.Controls.Add(new Label { Text = "Name:", AutoSize = true, Anchor = AnchorStyles.Left });
        table.Controls.Add(_label);

        var note = new Label
        {
            Text = "Add this component once for every row you want. All of them share one count.\r\n"
                + "Hits come from AutoHitCounter (its overlay server on port 16200). The component also\r\n"
                + "sets the custom variables \"Hits\" and \"Total Hits\".",
            AutoSize = true,
            Padding = new Padding(0, 7, 0, 0),
        };
        table.Controls.Add(note);
        table.SetColumnSpan(note, 2);

        Controls.Add(table);
        AutoSize = true;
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
