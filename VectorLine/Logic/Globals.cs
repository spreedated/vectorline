using neXn.Lib.ConfigurationHandler;
using System.Reflection;
using VectorLine.Models;

namespace VectorLine.Logic
{
    internal static class Globals
    {
        public static Assembly Assembly { get; } = typeof(Globals).Assembly;
        public static string AppLocalBaseUserPath { get; set; }
        public static ConfigurationHandler<Configuration> UserConfig { get; set; }
        public static LineupDatabase LineupDatabase { get; set; }
    }
}
