using System.Collections.Generic;

namespace EpiDashboard.Controls.Charting
{
    public enum ChartLineKind { Auto, Polygon, Smooth, Step }
    public enum ChartLineDashStyle { Dash, DashDot, DashDotDot, Dot, Solid }
    public enum ChartLegendDock { Left, Right, Top, Bottom }

    public abstract class ChartRenderOptions
    {
        public IList<string> ColumnNames { get; set; }
        public IList<string> StrataVariableNames { get; set; }
        public string GadgetTitle { get; set; }
        public double ChartWidth { get; set; }
        public double ChartHeight { get; set; }
        public int Palette { get; set; }
        public IList<string> PaletteColors { get; set; }
        public bool UseRefValues { get; set; }
        public bool ShowGridLines { get; set; }
        public bool ShowAnnotations { get; set; }
        public bool Y2ShowAnnotations { get; set; }
        public ChartLineKind Y2LineKind { get; set; }
        public ChartLineDashStyle Y2LineDashStyle { get; set; }
        public double Y2LineThickness { get; set; }
        public string YAxisFormat { get; set; }
        public string YAxisLabel { get; set; }
        public string Y2AxisLabel { get; set; }
        public string Y2AxisLegendTitle { get; set; }
        public string XAxisLabel { get; set; }
        public int XAxisLabelType { get; set; }
        public int XAxisAngle { get; set; }
        public string ChartTitle { get; set; }
        public string ChartSubTitle { get; set; }
        public string ChartStrataTitle { get; set; }
        public bool ShowLegend { get; set; }
        public bool ShowLegendBorder { get; set; }
        public bool ShowLegendVarNames { get; set; }
        public double LegendFontSize { get; set; }
        public ChartLegendDock LegendDock { get; set; }
        public double YAxisFontSize { get; set; }
        public double YAxisLabelFontSize { get; set; }
        public double XAxisFontSize { get; set; }
        public double XAxisLabelFontSize { get; set; }
    }
}
