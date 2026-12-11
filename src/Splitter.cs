using System.Collections.Generic;
using System.Linq;

namespace LiveSplit.AutoHitCounter;

/// <summary>Turns AutoHitCounter's running total into hits per split.</summary>
/// <remarks>
/// It remembers the total at the start of every split. Moving back (an undo) keeps the older start, so the hits of
/// the undone split come back to the split before it; a total that goes down (a hit removed by hand, or a reset of
/// the counter) lowers every start that is now too high.
/// </remarks>
public sealed class Splitter
{
    private readonly Dictionary<int, int> _starts = [];
    private int _index = -1;
    private int _total;

    /// <summary>Hits in the current split and in the whole run. Both are 0 while the timer is not running.</summary>
    public (int Split, int Run) Update(int index, int total)
    {
        if (total < _total)
        {
            foreach (int i in _starts.Keys.ToList())
            {
                _starts[i] = System.Math.Min(_starts[i], total);
            }
        }

        if (index < 0 || _index < 0)
        {
            _starts.Clear();
            _starts[System.Math.Max(index, 0)] = total;
        }
        else if (index > _index)
        {
            for (int i = _index + 1; i <= index; i++)
            {
                _starts[i] = total;
            }
        }

        _index = index;
        _total = total;
        if (index < 0)
        {
            return (0, 0);
        }

        int start = _starts.TryGetValue(index, out int s) ? s : total;
        return (total - start, total - _starts.Values.Min());
    }

    /// <summary>
    /// Hits in every split up to the current one, as the last <see cref="Update"/> counted them; empty while the
    /// timer is not running. They add up to the hits in the run.
    /// </summary>
    public int[] SplitHits()
    {
        var hits = new int[System.Math.Max(_index + 1, 0)];
        for (int i = 0; i < hits.Length; i++)
        {
            int end = i < _index ? _starts[i + 1] : _total;
            hits[i] = end - _starts[i];
        }

        return hits;
    }
}
