namespace EpiDashboard.Controls.Charting
{
    public sealed class LineChartRenderOptions : ChartRenderOptions
    {
        public ChartLineKind LineKind { get; set; }
        public double LineThickness { get; set; }
        public string Y2AxisFormat { get; set; }
    }
}
