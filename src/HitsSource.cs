using System.Linq;
using LiveSplit.Model;

namespace LiveSplit.AutoHitCounter;

/// <summary>
/// The connection and the count that every <see cref="HitsComponent"/> in the layout shares, so that a layout with
/// a row for the split and one for the run opens one connection and counts once.
/// </summary>
/// <remarks>
/// On a reset it hands the attempt's hits to <see cref="HitsHistory"/>, and a finished run's to <see cref="HitsPb"/>.
/// </remarks>
internal static class HitsSource
{
    public const string HitsVariable = "Hits";
    public const string TotalHitsVariable = "Total Hits";

    private const int Port = 16200;

    private static readonly object Lock = new();
    private static HitCounterClient _client;
    private static LiveSplitState _state;
    private static Splitter _splitter;
    private static int _users;
    private static (int Split, int Run)? _shown;

    /// <summary>Whether the connection to AutoHitCounter is open.</summary>
    public static bool Connected => _client?.Connected ?? false;

    public static void Acquire(LiveSplitState state)
    {
        lock (Lock)
        {
            if (_users++ == 0)
            {
                _client = new HitCounterClient(Port);
                _splitter = new Splitter();
                _shown = null;
                _state = state;
                _state.OnReset += Reset;
            }
        }
    }

    public static void Release()
    {
        lock (Lock)
        {
            if (--_users == 0)
            {
                _state.OnReset -= Reset;
                _state = null;
                _client.Dispose();
                _client = null;
                _splitter = null;
            }
        }
    }

    /// <summary>
    /// Hits in the current split and in the run, or null before AutoHitCounter has sent a total. Every component
    /// calls it on every frame: with the same split and total, the <see cref="Splitter"/> gives the same answer.
    /// </summary>
    public static (int Split, int Run)? Update(LiveSplitState state)
    {
        lock (Lock)
        {
            if (_client?.Total is not int total)
            {
                return null;
            }

            (int Split, int Run) hits = _splitter.Update(state.CurrentSplitIndex, total);
            if (hits != _shown)
            {
                _shown = hits;
                state.Run.Metadata.SetCustomVariable(HitsVariable, hits.Split.ToString());
                state.Run.Metadata.SetCustomVariable(TotalHitsVariable, hits.Run.ToString());
            }

            return hits;
        }
    }

    /// <summary>
    /// The timer was reset from <paramref name="phase"/>. The <see cref="Splitter"/> hasn't seen the reset yet, so
    /// it still holds the attempt's hits.
    /// </summary>
    private static void Reset(object sender, TimerPhase phase)
    {
        lock (Lock)
        {
            int[] hits = _splitter?.SplitHits().Take(_state.Run.Count).ToArray() ?? [];
            if (hits.Length == 0)
            {
                return;
            }

            bool finished = phase == TimerPhase.Ended;
            HitsHistory.Record(_state, hits, finished);
            if (finished)
            {
                HitsPb.Offer(_state.Run, hits);
            }
        }
    }
}
