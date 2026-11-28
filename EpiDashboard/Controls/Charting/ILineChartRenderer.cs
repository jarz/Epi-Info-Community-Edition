using System.Collections.Generic;
using System.Windows;
using EpiDashboard.Gadgets.Charting;

namespace EpiDashboard.Controls.Charting
{
    public interface ILineChartRenderer
    {
        // The returned element must implement IRenderedChart for export and clipboard commands.
        FrameworkElement Render(DashboardHelper dashboardHelper, LineChartRenderOptions options, List<XYColumnChartData> data);
    }
}
