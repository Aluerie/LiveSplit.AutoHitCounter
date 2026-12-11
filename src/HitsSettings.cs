using System.Xml;

namespace LiveSplit.AutoHitCounter;

/// <summary>The rows the component can show, in the order they are drawn.</summary>
public enum HitsRow
{
    /// <summary>"2 / 5": this split / this run.</summary>
    Ratio,

    /// <summary>"2": this split.</summary>
    Split,

    /// <summary>"5": this run.</summary>
    Total,
}

/// <summary>Which rows to show and their names, saved in the layout file.</summary>
public sealed class HitsSettings
{
    public static readonly HitsRow[] Rows = [HitsRow.Ratio, HitsRow.Split, HitsRow.Total];

    private static readonly string[] DefaultLabels = ["Hits", "Split Hits", "Total Hits"];

    public bool[] Show { get; } = [true, false, false];

    public string[] Labels { get; } = (string[])DefaultLabels.Clone();

    /// <summary>What the layout editor lists the row as.</summary>
    public static string Describe(HitsRow row) => row switch
    {
        HitsRow.Ratio => "Hits (Ratio): 2 / 5",
        HitsRow.Split => "Hits (Current Split): 2",
        _ => "Hits (Total): 5",
    };

    public XmlNode Save(XmlDocument document)
    {
        XmlElement settings = document.CreateElement("Settings");
        Add(document, settings, "Version", "2");
        foreach (HitsRow row in Rows)
        {
            Add(document, settings, $"Show{row}", Show[(int)row] ? "True" : "False");
            Add(document, settings, $"{row}Label", Labels[(int)row]);
        }

        return settings;
    }

    /// <summary>Read what <see cref="Save"/> wrote. Version 1 had no settings: it showed only the ratio.</summary>
    public void Load(XmlNode settings)
    {
        foreach (HitsRow row in Rows)
        {
            int i = (int)row;
            Show[i] = settings?[$"Show{row}"]?.InnerText is string show ? show == "True" : row == HitsRow.Ratio;
            Labels[i] = settings?[$"{row}Label"]?.InnerText ?? DefaultLabels[i];
        }
    }

    private static void Add(XmlDocument document, XmlElement parent, string name, string value)
    {
        XmlElement element = document.CreateElement(name);
        element.InnerText = value;
        parent.AppendChild(element);
    }
}
