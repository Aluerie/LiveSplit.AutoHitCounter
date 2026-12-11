using System.Windows.Forms;

namespace LiveSplit.AutoHitCounter;

/// <summary>The component's page in the layout editor: a checkbox and a name for every row.</summary>
public sealed class HitsSettingsControl : UserControl
{
    private readonly HitsSettings _settings;
    private readonly CheckBox[] _show = new CheckBox[HitsSettings.Rows.Length];
    private readonly TextBox[] _labels = new TextBox[HitsSettings.Rows.Length];

    public HitsSettingsControl(HitsSettings settings)
    {
        _settings = settings;

        var table = new TableLayoutPanel
        {
            ColumnCount = 2,
            AutoSize = true,
            Dock = DockStyle.Top,
            Padding = new Padding(7),
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        table.Controls.Add(new Label { Text = "Row", AutoSize = true });
        table.Controls.Add(new Label { Text = "Name", AutoSize = true });
        foreach (HitsRow row in HitsSettings.Rows)
        {
            int i = (int)row;
            _show[i] = new CheckBox { Text = HitsSettings.Describe(row), AutoSize = true };
            _show[i].CheckedChanged += (_, _) => _settings.Show[i] = _show[i].Checked;
            _labels[i] = new TextBox { Dock = DockStyle.Fill };
            _labels[i].TextChanged += (_, _) => _settings.Labels[i] = _labels[i].Text;
            table.Controls.Add(_show[i]);
            table.Controls.Add(_labels[i]);
        }

        var note = new Label
        {
            Text = "This split / this run, from AutoHitCounter (its overlay server on port 16200).\r\n"
                + "The component also sets the custom variables \"Hits\" and \"Total Hits\".",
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
        foreach (HitsRow row in HitsSettings.Rows)
        {
            int i = (int)row;
            _show[i].Checked = _settings.Show[i];
            _labels[i].Text = _settings.Labels[i];
        }
    }
}
