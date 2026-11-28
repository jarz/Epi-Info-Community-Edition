using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media.Imaging;
using EpiDashboard;
using EpiDashboard.Gadgets.Charting;

namespace EpiDashboard.Controls.Charting
{
    public interface IChart : IRenderedChart
    {
        void ToImageFile(string fileName, bool includeGrid = true);
        BitmapSource ToBitmapSource(bool includeGrid = true);
        DashboardHelper DashboardHelper { get; set; }

        IChartSettings Settings { get; set; }
        GadgetParameters Parameters { get; set; }
        string SubTitle { get; set; }
        string StrataTitle { get; set; }
    }
}
