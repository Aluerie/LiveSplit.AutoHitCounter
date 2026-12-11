using System;
using System.Linq;
using LiveSplit.Model;

namespace LiveSplit.AutoHitCounter;

/// <summary>
/// The hits PB: the hits per split of the finished run with the fewest hits. It is kept in the splits file as the
/// permanent custom variable "Hits PB" ("0,2,1,0"), so it is saved along with the splits.
/// </summary>
internal static class HitsPb
{
    public const string Variable = "Hits PB";

    private static string _parsedText;
    private static int[] _parsed;

    /// <summary>The PB's hits per split, or null when there is none or it doesn't fit the splits' segments.</summary>
    public static int[] Read(IRun run)
    {
        string text = run.Metadata.CustomVariables.TryGetValue(Variable, out CustomVariable variable)
            ? variable.Value
            : null;
        if (text != _parsedText)
        {
            _parsedText = text;
            _parsed = Parse(text);
        }

        return _parsed?.Length == run.Count ? _parsed : null;
    }

    /// <summary>Make a finished run's hits the PB if it has fewer hits than the PB, or there is none.</summary>
    /// <returns>Whether it did.</returns>
    public static bool Offer(IRun run, int[] hits)
    {
        if (hits.Length != run.Count || Read(run) is int[] pb && pb.Sum() <= hits.Sum())
        {
            return false;
        }

        run.Metadata.CustomVariables[Variable] = new CustomVariable(string.Join(",", hits), true);
        run.HasChanged = true;
        return true;
    }

    /// <summary>
    /// The run's hits minus the PB's, like LiveSplit's delta for time: as it stood at the last split, worse once the
    /// current split has more hits than the PB had in it.
    /// </summary>
    public static int Delta(int[] pb, int index, int split, int run)
    {
        if (index >= pb.Length)
        {
            return run - pb.Sum();
        }

        return run - split - pb.Take(index).Sum() + Math.Max(0, split - pb[index]);
    }

    private static int[] Parse(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        string[] parts = text.Split(',');
        var hits = new int[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            if (!int.TryParse(parts[i].Trim(), out hits[i]) || hits[i] < 0)
            {
                return null;
            }
        }

        return hits;
    }
}
