using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using System.Timers;
using VectorLine.Models;

namespace VectorLine.Logic
{
    public class CSGsiListener
    {
        private readonly ILogger _logger;
        private readonly Timer _signalTimer;
        private Task _listener;
        private static readonly JsonSerializerOptions _serializerOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public bool GsiSignalDetected { get; private set; }
        public GsiPayload LastReceivedPayload { get; private set; }

        public event EventHandler<GsiPayload> GsiPayloadReceived;

        private void ParseJson(string json)
        {
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                try
                {
                    this.LastReceivedPayload = JsonSerializer.Deserialize<GsiPayload>(json, _serializerOptions);

                    this.GsiPayloadReceived?.Invoke(this, this.LastReceivedPayload);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to parse GSI payload.");
                }
            }
        }

        #region Ctor
        public CSGsiListener(ILogger logger = null)
        {
            _logger = logger;
            _signalTimer = new()
            {
                Interval = TimeSpan.FromMinutes(1).TotalMilliseconds
            };
            _signalTimer.Start();

            _signalTimer.Elapsed += (s, e) =>
            {
                this.GsiSignalDetected = false;
            };
        }
        #endregion

        public void Start()
        {
            if (_listener != null)
            {
                return;
            }

            _listener = Task.Run(async () =>
            {
                HttpListener listener = new();
                listener.Prefixes.Add("http://127.0.0.1:31337/");
                listener.Start();

                while (true)
                {
                    var context = await listener.GetContextAsync();

                    using var reader = new StreamReader(context.Request.InputStream);
                    string json = await reader.ReadToEndAsync();

                    this.ParseJson(json);

                    _signalTimer.Stop();
                    this.GsiSignalDetected = true;
                    _signalTimer.Start();

                    context.Response.StatusCode = 200;
                    context.Response.Close();
                }
            });
        }

        public void Stop()
        {
            if (_listener == null)
            {
                return;
            }

            _listener.Dispose();
            _listener = null;
        }
    }
}
