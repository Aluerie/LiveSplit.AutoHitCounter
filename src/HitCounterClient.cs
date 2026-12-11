using System;
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace LiveSplit.AutoHitCounter;

/// <summary>Keeps the latest total of hits from AutoHitCounter's overlay server.</summary>
/// <remarks>
/// AutoHitCounter can start and close at any time: while it is not there, the client tries again every few seconds.
/// </remarks>
public sealed class HitCounterClient : IDisposable
{
    private static readonly TimeSpan Retry = TimeSpan.FromSeconds(3);

    private readonly Uri _uri;
    private readonly CancellationTokenSource _stop = new();
    private readonly JavaScriptSerializer _json = new();
    private int _total = -1;

    public HitCounterClient(int port)
    {
        _uri = new Uri($"ws://localhost:{port}/");
        Task.Run(RunAsync);
    }

    /// <summary>The latest total, or null before AutoHitCounter has sent one.</summary>
    public int? Total => Volatile.Read(ref _total) is int t && t >= 0 ? t : null;

    /// <summary>Whether the connection to AutoHitCounter is open.</summary>
    public bool Connected { get; private set; }

    public void Dispose() => _stop.Cancel();

    private async Task RunAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            try
            {
                using var socket = new ClientWebSocket();
                await socket.ConnectAsync(_uri, _stop.Token).ConfigureAwait(false);
                Connected = true;
                await ReadAsync(socket).ConfigureAwait(false);
            }
            catch (Exception) when (!_stop.IsCancellationRequested)
            {
                // Not running, or closed: try again below.
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                Connected = false;
            }

            try
            {
                await Task.Delay(Retry, _stop.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    private async Task ReadAsync(ClientWebSocket socket)
    {
        var buffer = new byte[64 * 1024];
        using var message = new MemoryStream();
        while (socket.State == WebSocketState.Open)
        {
            WebSocketReceiveResult result =
                await socket.ReceiveAsync(new ArraySegment<byte>(buffer), _stop.Token).ConfigureAwait(false);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                return;
            }

            message.Write(buffer, 0, result.Count);
            if (!result.EndOfMessage)
            {
                continue;
            }

            if (result.MessageType == WebSocketMessageType.Text)
            {
                Handle(Encoding.UTF8.GetString(message.GetBuffer(), 0, (int)message.Length));
            }

            message.SetLength(0);
        }
    }

    /// <summary>Read <c>{"type": "state", "data": {"totalHits": 3, ...}}</c>; other messages are ignored.</summary>
    private void Handle(string text)
    {
        try
        {
            if (_json.DeserializeObject(text) is Dictionary<string, object> m
                && m.TryGetValue("type", out object type) && (type as string) == "state"
                && m.TryGetValue("data", out object data) && data is Dictionary<string, object> d
                && d.TryGetValue("totalHits", out object hits))
            {
                Volatile.Write(ref _total, Convert.ToInt32(hits));
            }
        }
        catch (Exception)
        {
            // Not JSON, or not the shape above: skip it.
        }
    }
}
