using System.Windows.Media;

namespace WpfSortBoxDemo.Controls
{
    public static class SortIconGeometries
    {
        public static Geometry ArrowDown { get; } =
            Geometry.Parse("M8,13 L4,9 L4.9,8.1 L7.3,10.5 V4 H8.7 V10.5 L11.1,8.1 L12,9 Z");

        public static Geometry Star { get; } =
            Geometry.Parse("M8,1.5 L9.91,5.37 L14.18,5.99 L11.09,9 L11.82,13.26 L8,11.25 L4.18,13.26 L4.91,9 L1.82,5.99 L6.09,5.37 Z");

        public static Geometry Check { get; } =
            Geometry.Parse("M2,8 L6,12 L14,3.5 L12.6,2.1 L6,10.2 L3.4,7.6 Z");
    }
}
