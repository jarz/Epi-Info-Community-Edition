using System.Collections.Generic;
using System.Windows;
using EpiDashboard.Gadgets.Charting;

namespace EpiDashboard.Controls.Charting
{
    public interface IColumnChartRenderer
    {
        // The returned element must implement IRenderedChart for export and clipboard commands.
        FrameworkElement Render(DashboardHelper dashboardHelper, ColumnChartRenderOptions options, List<XYColumnChartData> data);
    }
}
