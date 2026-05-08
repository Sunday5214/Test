using System.Windows.Media;

namespace WpfSortBoxDemo.Controls
{
    public class SortOption
    {
        public SortType Type { get; set; }

        public string Text { get; set; } = string.Empty;

        public Geometry? IconGeometry { get; set; }

        public bool UseAccentWhenSelected { get; set; }

        public Brush SelectedForegroundBrush =>
            (Brush)new BrushConverter().ConvertFromString(
                UseAccentWhenSelected ? "#5AC8D8" : "#F5F5F5");
    }
}
