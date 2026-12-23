using System.Windows.Media;

namespace BetterAudio.ColorTool
{
    public class ColorItemViewModel
    {
        public ColorItemViewModel() { }

        public string Name { get; set; }
        public string Opacity { get; set; }
        public SolidColorBrush Color { get; set; }
    }
}
