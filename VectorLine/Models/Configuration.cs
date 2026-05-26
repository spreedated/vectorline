using neXn.Ui.Models;

namespace VectorLine.Models
{
    internal sealed class Configuration
    {
        public Location WindowLocation { get; set; }
        public Location OverlayLocation { get; set; }
        public bool TopMostOverlay { get; set; } = true;
    }
}
