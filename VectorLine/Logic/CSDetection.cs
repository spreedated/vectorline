using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Timers;

namespace VectorLine.Logic
{
    public class CSDetection
    {
        public bool IsCSRunning { get; private set; }
        public int Pid { get; private set; }

        public event EventHandler<bool> CS2StateChanged;

        private readonly Timer _detectionTimer;
        private readonly ILogger _logger;

        #region Ctor
        public CSDetection(ILogger logger = null)
        {
            _logger = logger;

            _detectionTimer = new()
            {
                Interval = 1000
            };
            _detectionTimer.Elapsed += this.OnDetectionTimerElapsed;
        }
        #endregion

        private void OnDetectionTimerElapsed(object sender, ElapsedEventArgs e)
        {
            Process[] processes = Process.GetProcessesByName("cs2");

            if (processes.Length <= 0)
            {
                if (this.IsCSRunning)
                {
                    _logger?.LogInformation("CS2 closed.");
                }

                this.IsCSRunning = false;
                this.CS2StateChanged?.Invoke(this, false);

                return;
            }

            if (this.IsCSRunning)
            {
                return;
            }

            this.Pid = processes[0].Id;
            this.IsCSRunning = true;

            _logger?.LogInformation("CS2 process detected with PID: {Pid}", this.Pid);

            this.CS2StateChanged?.Invoke(this, true);
        }

        public void Start()
        {
            if (!_detectionTimer.Enabled)
            {
                _detectionTimer?.Start();
            }
        }

        public void Stop()
        {
            if (_detectionTimer.Enabled)
            {
                _detectionTimer?.Stop();
            }
        }
    }
}
