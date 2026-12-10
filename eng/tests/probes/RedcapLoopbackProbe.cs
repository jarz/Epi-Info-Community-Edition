using System;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Epi.Data.REDCap;

class RedcapLoopbackProbe
{
    const string Records = "[{\"record_id\":\"1\",\"age\":\"42\",\"birth_date\":\"2024-02-29\",\"score\":\"3.5\",\"consent___1\":\"1\"}]";
    const string Metadata = "[{\"field_name\":\"record_id\",\"field_type\":\"text\",\"text_validation_type_or_show_slider_number\":\"\"},{\"field_name\":\"age\",\"field_type\":\"text\",\"text_validation_type_or_show_slider_number\":\"integer\"},{\"field_name\":\"birth_date\",\"field_type\":\"text\",\"text_validation_type_or_show_slider_number\":\"date_ymd\"},{\"field_name\":\"score\",\"field_type\":\"text\",\"text_validation_type_or_show_slider_number\":\"number\"},{\"field_name\":\"consent\",\"field_type\":\"checkbox\",\"text_validation_type_or_show_slider_number\":\"\"}]";

    static int Main()
    {
        TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        Task server = Task.Run(() => Serve(listener));
        try
        {
            REDCapDataSource source = new REDCapDataSource();
            source.ConnectionString = "http://127.0.0.1:" + port + "/api/@synthetic-token@mock_records";
            DataTable rows = source.GetTableData("mock_records");
            if (rows.Rows.Count != 1) throw new Exception("Expected exactly one imported record.");
            if (rows.Columns["age"].DataType != typeof(int) || (int)rows.Rows[0]["age"] != 42)
                throw new Exception("Integer metadata was not applied to the age field.");
            if (rows.Columns["birth_date"].DataType != typeof(DateTime) || ((DateTime)rows.Rows[0]["birth_date"]).Date != new DateTime(2024, 2, 29))
                throw new Exception("Date metadata was not applied to the birth_date field.");
            if (rows.Columns["score"].DataType != typeof(double) || (double)rows.Rows[0]["score"] != 3.5)
                throw new Exception("Numeric metadata was not applied to the score field.");
            if (rows.Columns["consent___1"].DataType != typeof(bool) || !(bool)rows.Rows[0]["consent___1"])
                throw new Exception("Checkbox metadata was not applied to the consent field.");
            if (!server.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException("Loopback REDCap server did not finish both requests.");
            Console.WriteLine("REDCap loopback adapter: records, metadata, integer/date/number/checkbox conversions passed.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine("REDCap loopback adapter failed: " + exception);
            return 1;
        }
        finally
        {
            listener.Stop();
        }
    }

    static void Serve(TcpListener listener)
    {
        try
        {
            for (int request = 0; request < 2; request++)
            {
                using (TcpClient client = listener.AcceptTcpClient())
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.ASCII, false, 1024, true))
                {
                    string requestLine = reader.ReadLine();
                    string line;
                    int contentLength = 0;
                    while (!String.IsNullOrEmpty(line = reader.ReadLine()))
                    {
                        if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                            contentLength = Int32.Parse(line.Substring("Content-Length:".Length).Trim());
                    }
                    char[] body = new char[contentLength];
                    int read = 0;
                    while (read < body.Length)
                    {
                        int count = reader.Read(body, read, body.Length - read);
                        if (count == 0) throw new EndOfStreamException("Incomplete REDCap request body.");
                        read += count;
                    }
                    string form = new string(body);
                    if (requestLine == null || !requestLine.StartsWith("POST ", StringComparison.Ordinal) ||
                        !form.Contains("token=synthetic-token"))
                        throw new Exception("Unexpected REDCap request or token.");

                    string response;
                    if (form.Contains("content=record")) response = Records;
                    else if (form.Contains("content=metadata")) response = Metadata;
                    else throw new Exception("Unexpected REDCap content request: " + form);

                    byte[] payload = Encoding.UTF8.GetBytes(response);
                    byte[] headers = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: application/json\r\nContent-Length: " + payload.Length + "\r\nConnection: close\r\n\r\n");
                    stream.Write(headers, 0, headers.Length);
                    stream.Write(payload, 0, payload.Length);
                }
            }
        }
        catch (Exception exception)
        {
            throw new AggregateException("Loopback REDCap server failed.", exception);
        }
    }
}
