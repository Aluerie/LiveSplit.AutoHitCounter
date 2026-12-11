using System;
using System.Xml;

namespace LiveSplit.AutoHitCounter;

/// <summary>What a row of the component shows.</summary>
public enum HitsRow
{
    /// <summary>"2 / 5": this split / this run.</summary>
    Ratio,

    /// <summary>"2": this split.</summary>
    Split,

    /// <summary>"5": this run.</summary>
    Total,

    /// <summary>"4": the hits PB's hits.</summary>
    PbTotal,

    /// <summary>"+1": this run's hits against the hits PB's.</summary>
    PbDelta,
}

/// <summary>The row a component shows and its name, saved in the layout file.</summary>
public sealed class HitsSettings
{
    public static readonly HitsRow[] Rows = [HitsRow.Ratio, HitsRow.Split, HitsRow.Total, HitsRow.PbTotal, HitsRow.PbDelta];

    public HitsRow Row { get; set; } = HitsRow.Ratio;

    public string Label { get; set; } = DefaultLabel(HitsRow.Ratio);

    public static string DefaultLabel(HitsRow row) => row switch
    {
        HitsRow.Ratio => "Hits",
        HitsRow.Split => "Split Hits",
        HitsRow.Total => "Total Hits",
        HitsRow.PbTotal => "PB Hits",
        _ => "Hits vs PB",
    };

    /// <summary>What the layout editor lists the row as.</summary>
    public static string Describe(HitsRow row) => row switch
    {
        HitsRow.Ratio => "Hits (Ratio): 2 / 5",
        HitsRow.Split => "Hits (Current Split): 2",
        HitsRow.Total => "Hits (Total): 5",
        HitsRow.PbTotal => "Hits (PB Total): 4",
        _ => "Hits (PB Delta): +1",
    };

    public XmlNode Save(XmlDocument document)
    {
        XmlElement settings = document.CreateElement("Settings");
        Add(document, settings, "Version", "3");
        Add(document, settings, "Row", Row.ToString());
        Add(document, settings, "Label", Label);
        return settings;
    }

    /// <summary>
    /// Read what <see cref="Save"/> wrote. Version 1 had no settings and showed the ratio; version 2 could show
    /// several rows in one component, of which the first one shown is kept.
    /// </summary>
    public void Load(XmlNode settings)
    {
        Row = HitsRow.Ratio;
        if (Enum.TryParse(settings?["Row"]?.InnerText, out HitsRow row))
        {
            Row = row;
        }
        else
        {
            foreach (HitsRow r in Rows)
            {
                if (settings?[$"Show{r}"]?.InnerText == "True")
                {
                    Row = r;
                    break;
                }
            }
        }

        Label = settings?["Label"]?.InnerText ?? settings?[$"{Row}Label"]?.InnerText ?? DefaultLabel(Row);
    }

    private static void Add(XmlDocument document, XmlElement parent, string name, string value)
    {
        XmlElement element = document.CreateElement(name);
        element.InnerText = value;
        parent.AppendChild(element);
    }
}
