namespace EpiDashboard.Controls.Charting
{
    public interface IRenderedChart
    {
        string ToHTML(string htmlFileName = "", int count = 0, bool includeImage = true, bool includeFullData = false, bool ForWeb = false);
        string SendDataToString();
        void SaveImageToFile();
        void CopyImageToClipboard();
        void CopyAllDataToClipboard();
    }
}
