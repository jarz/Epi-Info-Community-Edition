using System.Windows.Controls;

namespace EpiDashboard.Controls.Charting
{
    public enum ColumnComposition { SideBySide, Stacked, Stacked100 }
    public enum ColumnBarKind { Block, Cylinder, Rectangle, RoundedBlock }
    public sealed class ColumnChartRenderOptions : ChartRenderOptions
    {
        public bool UseDiffColors { get; set; }
        public ColumnComposition Composition { get; set; }
        public BarSpacing BarSpace { get; set; }
        public Orientation Orientation { get; set; }
        public ColumnBarKind BarKind { get; set; }
        public int Y2AxisType { get; set; }
        public double YAxisFrom { get; set; }
        public double YAxisTo { get; set; }
        public double YAxisStep { get; set; }
        public string YAxisStacked100Label { get; set; }
    }
}
