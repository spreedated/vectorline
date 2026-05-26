using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using VectorLine.Models;

namespace VectorLine.Logic
{
    public class LineupDatabase
    {
        private readonly ILogger _logger;
        private readonly List<Map> _mapGrenadeLineups = [];

        public Map[] MapGrenadeLineups
        {
            get => [.. _mapGrenadeLineups];
        }

        public int MapCount
        {
            get
            {
                return _mapGrenadeLineups.DistinctBy(x => x.MapName).Count();
            }
        }

        public int LineupCount
        {
            get
            {
                return _mapGrenadeLineups.Count > 0 ? _mapGrenadeLineups.Sum(x => x.Lineups.Length) : 0;
            }
        }

        public event EventHandler DatabaseUpdated;

        #region Ctor
        public LineupDatabase(ILogger logger = null)
        {
            _logger = logger;
        }
        #endregion

        public async Task LoadDatabaseAsync()
        {
            _mapGrenadeLineups.Clear();

            foreach (string f in Directory.GetFiles(Path.Combine(Globals.AppLocalBaseUserPath, "db"), "*.json"))
            {
                _mapGrenadeLineups.Add(JsonSerializer.Deserialize<Map>(await File.ReadAllTextAsync(f)));

                if (_mapGrenadeLineups[^1] == null)
                {
                    continue;
                }

                foreach (GrenadeLineup lineup in _mapGrenadeLineups[^1].Lineups)
                {
                    if (!Directory.Exists(Path.Combine(Globals.AppLocalBaseUserPath, "db", _mapGrenadeLineups[^1].MapName)))
                    {
                        continue;
                    }

                    List<string> images = [];

                    foreach (string image in Directory.GetFiles(Path.Combine(Globals.AppLocalBaseUserPath, "db", _mapGrenadeLineups[^1].MapName), "*.jpg").Where(x => x.Contains(lineup.Id, StringComparison.InvariantCultureIgnoreCase)).OrderBy(x => x))
                    {
                        if (image.Contains("preview"))
                        {
                            lineup.PreviewImage = image;
                            continue;
                        }

                        images.Add(image);
                    }

                    lineup.Images = [.. images];
                }

            }

            _logger?.LogTrace("Loaded {Count} grenade lineups from database.", _mapGrenadeLineups.Count);
            this.DatabaseUpdated?.Invoke(this, EventArgs.Empty);
        }
    }
}
