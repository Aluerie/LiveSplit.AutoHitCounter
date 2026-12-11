using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using LiveSplit.Model;

namespace LiveSplit.AutoHitCounter;

/// <summary>
/// Every attempt's hits, one JSON line per attempt in a file next to the splits ("Run.lss" → "Run.hits.jsonl").
/// </summary>
/// <remarks>
/// "started" is the attempt's start in UTC, as in the splits file's attempt history, so a line can be matched with
/// the attempt's times there. Lines are only appended, so a failed write can't damage earlier attempts.
/// </remarks>
internal static class HitsHistory
{
    private static readonly JavaScriptSerializer Json = new();

    /// <summary>The history file of the splits, or null while they have never been saved.</summary>
    public static string PathOf(IRun run) =>
        string.IsNullOrEmpty(run.FilePath) ? null : Path.ChangeExtension(run.FilePath, ".hits.jsonl");

    /// <summary>Append an attempt that reached the splits in <paramref name="hits"/>.</summary>
    public static void Record(LiveSplitState state, int[] hits, bool finished)
    {
        if (PathOf(state.Run) is not string path)
        {
            return;
        }

        var attempt = new Dictionary<string, object>
        {
            ["started"] = Format(state.AttemptStarted.Time),
            ["ended"] = Format(state.AttemptEnded.Time),
            ["finished"] = finished,
            ["splits"] = state.Run.Take(hits.Length).Select(s => s.Name).ToArray(),
            ["hits"] = hits,
        };

        try
        {
            File.AppendAllText(path, Json.Serialize(attempt) + "\n", new UTF8Encoding(false));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // LiveSplit has no place to show the error, and it must not stop the reset.
        }
    }

    /// <remarks>LiveSplit keeps attempt times in UTC, but not always marked as UTC.</remarks>
    private static string Format(DateTime time) =>
        (time.Kind == DateTimeKind.Local ? time.ToUniversalTime() : time).ToString("yyyy-MM-ddTHH:mm:ssZ", System.Globalization.CultureInfo.InvariantCulture);
}
