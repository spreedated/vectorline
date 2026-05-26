#pragma warning disable S6561

using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using Serilog.Extensions.Logging;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using VectorLine.Logic;
using VectorLine.Models;
using VectorLine.ViewElements;
using VectorLine.Views;
using static Enumerations;

namespace VectorLine.ViewModels
{
    public partial class OverlayViewModel : ViewModelBase
    {
        private readonly ILogger _logger = new SerilogLoggerProvider().CreateLogger(nameof(OverlayViewModel));

        [ObservableProperty]
        public partial Window Instance { get; set; }

        [ObservableProperty]
        public partial bool ShowCurrentGameState { get; set; }

        [ObservableProperty]
        public partial bool ShowMapInfos { get; set; }

        [ObservableProperty]
        public partial string CurrentMap { get; set; }

        partial void OnCurrentMapChanged(string oldValue, string newValue)
        {
            if (oldValue == newValue)
            {
                return;
            }

            this.OnMapChanged();
        }

        [ObservableProperty]
        public partial Teamsides CurrentTeam { get; set; }

        partial void OnCurrentTeamChanged(Teamsides value)
        {
            this.OnMapChanged();
        }

        #region Ctor
        public OverlayViewModel()
        {
            _logger.LogTrace("OverlayViewModel initialized.");

            if (Design.IsDesignMode)
            {
                this.ShowCurrentGameState = true;
                this.ShowMapInfos = true;

                this.GsiSignal = true;
                this.GsiPayload = new GsiPayload()
                {
                    Map = new MapInfo()
                    {
                        Name = "de_dust2",
                        Mode = "competitive",
                        Phase = "live",
                        Round = 5
                    },
                    Player = new PlayerInfo()
                    {
                        State = new PlayerState()
                        {
                            Health = 100,
                            Armor = 50,
                            Helmet = true,
                            Money = 800,
                            RoundKillHs = 2,
                            RoundKills = 32,
                            Smoked = 11,
                            Flashed = 0,
                            Burning = 45,
                            EquipValue = 11450
                        },
                        Team = "T",
                        Name = "LoneVectoR"
                    },
                    Round = new RoundInfo()
                    {
                        Bomb = "planted",
                        Phase = "live",
                        WinTeam = "CT"
                    }
                };
            }

            if (!Design.IsDesignMode)
            {
                Task.Run(async () =>
                {
                    Globals.LineupDatabase = new(_logger);
                    Globals.LineupDatabase.DatabaseUpdated += (s, e) =>
                    {
                        this.IsDatabaseLoaded = true;
                        this.LineupCount = Globals.LineupDatabase.LineupCount;
                        this.MapLineups = new ObservableCollection<Map>(Globals.LineupDatabase.MapGrenadeLineups);
                    };
                    await Globals.LineupDatabase.LoadDatabaseAsync();

                    csDetection = new CSDetection(_logger);
                    csDetection.Start();

                    csDetection.CS2StateChanged += (s, e) =>
                    {
                        this.Cs2Running = e;

                        if (this.GsiSignal)
                        {
                            this.GsiSignal = false;
                        }
                    };

                    gsiListener = new CSGsiListener(_logger);
                    gsiListener.Start();

                    gsiListener.GsiPayloadReceived += (s, e) =>
                    {
                        this.GsiPayload = e;

                        this.ShowCurrentGameState = e.Map != null && !string.IsNullOrEmpty(e.Map.Name);
                        this.ShowMapInfos = e.Map != null && !string.IsNullOrEmpty(e.Map.Name);
                        this.LastGsiSignal = DateTime.Now;
                    };

                    gsiSignalTimer = new()
                    {
                        Interval = 1000
                    };
                    gsiSignalTimer.Elapsed += (s, e) =>
                    {
                        if (this.LastGsiSignal == default)
                        {
                            this.GsiSignal = false;
                            return;
                        }

                        this.LastGsiSignalSecondsAgo = (int)(DateTime.Now - this.LastGsiSignal).TotalSeconds;
                        this.GsiSignal = this.LastGsiSignalSecondsAgo < 30;
                    };
                    gsiSignalTimer.Start();
                });
            }
        }
        #endregion

        private void OnMapChanged()
        {
            Dispatcher.UIThread.Invoke(() =>
            {
                StackPanel s = ((Overlay)this.Instance).LineupCardsStack;
                s.Children.Clear();
            });

            if (string.IsNullOrEmpty(this.CurrentMap))
            {
                return;
            }

            if (!this.MapLineups.Any(x => x.MapName == this.CurrentMap))
            {
                return;
            }

            foreach (GrenadeLineup gl in this.MapLineups.First(x => x.MapName == this.CurrentMap).Lineups.Where(x => x.Side.ToString() == this.GsiPayload.Player.Team))
            {
                Dispatcher.UIThread.Invoke(() =>
                {
                    LineupCard card = new()
                    {
                        Title = gl.Name,
                        Description = gl.Description,
                        Thumbnail = gl.PreviewImage == null ? null : new(Path.Combine(Globals.AppLocalBaseUserPath, "db", this.CurrentMap, gl.PreviewImage)),
                        Tags = gl.Tags,
                        Technique = gl.Technique
                    };

                    StackPanel s = ((Overlay)this.Instance).LineupCardsStack;
                    s.Children.Add(card);
                });
            }
        }

        #region CS Detection
        private CSDetection csDetection;
        [ObservableProperty]
        public partial bool Cs2Running { get; set; }
        #endregion

        #region Gsi Signal
        private CSGsiListener gsiListener;
        private Timer gsiSignalTimer;

        [ObservableProperty]
        public partial bool GsiSignal { get; set; }

        [ObservableProperty]
        public partial bool GsiInstalled { get; set; }

        [ObservableProperty]
        public partial DateTime LastGsiSignal { get; set; }

        [ObservableProperty]
        public partial int LastGsiSignalSecondsAgo { get; set; }

        [ObservableProperty]
        public partial GsiPayload GsiPayload { get; set; }
        partial void OnGsiPayloadChanged(GsiPayload value)
        {
            this.CurrentMap = value.Map?.Name;
            this.CurrentTeam = value.Player?.Team switch
            {
                "T" => Teamsides.T,
                "CT" => Teamsides.CT
            };
        }
        #endregion

        #region Database
        [ObservableProperty]
        public partial bool IsDatabaseLoaded { get; set; }
        
        [ObservableProperty]
        public partial int LineupCount { get; set; }

        [ObservableProperty]
        public partial ObservableCollection<Map> MapLineups { get; set; }
        #endregion
    }
}
