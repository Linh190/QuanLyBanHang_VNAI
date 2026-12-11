using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;

namespace _02_VuNgocLinh
{
    /// <summary>Một thanh của biểu đồ thanh ngang (dữ liệu truyền vào BieuDoNgang.Nap).</summary>
    public class VnaiBarItem
    {
        /// <summary>Tên hiển thị bên trái thanh.</summary>
        public string Label { get; set; }

        /// <summary>Giá trị (độ dài thanh tỷ lệ theo giá trị lớn nhất).</summary>
        public int Value { get; set; }

        /// <summary>Chữ nhỏ cạnh con số (vd. "2 khóa"); để trống nếu không cần.</summary>
        public string Note { get; set; }

        /// <summary>Chữ hiển thị thay cho con số Value (vd. "12,5 tr"); để trống thì hiện Value. Khi có ValueText thì không vẽ Note.</summary>
        public string ValueText { get; set; }

        public VnaiBarItem() { }

        public VnaiBarItem(string label, int value, string note)
        {
            Label = label;
            Value = value;
            Note = note;
        }
    }

    /// <summary>
    /// Nạp dữ liệu vào điều khiển Chart có sẵn trong Toolbox của Visual Studio (nhóm Data,
    /// System.Windows.Forms.DataVisualization.Charting.Chart) để hiện thành biểu đồ thanh ngang:
    /// mỗi dòng một thanh, tên ở bên trái, giá trị ở đầu thanh.
    /// Dùng chung cho các trang tổng quan và báo cáo thống kê.
    ///
    /// Dữ liệu là danh sách VnaiBarItem (Label, Value, ValueText, Note).
    /// Chart.Tag (nếu là chuỗi) là chữ hiện khi chưa có dữ liệu; đặt trong Designer.
    /// Hình thức của biểu đồ (loại Bar, màu, nhãn) được thiết lập ở đây; khung Chart được kéo thả từ Toolbox.
    /// </summary>
    public static class BieuDoNgang
    {
        private static readonly Color[] MauThanh =
        {
            Color.FromArgb(99, 102, 241),   // indigo
            Color.FromArgb(14, 165, 233),   // sky
            Color.FromArgb(16, 185, 129),   // emerald
            Color.FromArgb(245, 158, 11),   // amber
            Color.FromArgb(139, 92, 246),   // violet
            Color.FromArgb(20, 184, 166)    // teal
        };

        private static readonly Color MauChu = Color.FromArgb(15, 23, 42);
        private static readonly Color MauChuPhu = Color.FromArgb(100, 116, 139);

        /// <summary>Thay toàn bộ dữ liệu của biểu đồ. items = null hoặc rỗng thì hiện chữ "chưa có dữ liệu".</summary>
        public static void Nap(Chart chart, IEnumerable<VnaiBarItem> items)
        {
            if (chart == null) return;

            string chuTrong = chart.Tag as string;
            if (string.IsNullOrEmpty(chuTrong)) chuTrong = "Chưa có dữ liệu";

            chart.Titles.Clear();
            chart.Legends.Clear();
            chart.BorderlineWidth = 0;
            chart.AntiAliasing = AntiAliasingStyles.All;
            chart.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

            ChartArea vung = chart.ChartAreas.Count == 0 ? chart.ChartAreas.Add("VungBieuDo") : chart.ChartAreas[0];
            Series day = chart.Series.Count == 0 ? chart.Series.Add("GiaTri") : chart.Series[0];

            // ── khung vẽ ──
            vung.BackColor = Color.Transparent;
            vung.BorderWidth = 0;
            vung.AxisX.IsReversed = true;                       // dòng đầu tiên nằm trên cùng
            vung.AxisX.Interval = 1;                            // hiện đủ tên mọi dòng
            vung.AxisX.MajorGrid.Enabled = false;
            vung.AxisX.MajorTickMark.Enabled = false;
            vung.AxisX.LineColor = Color.FromArgb(226, 232, 240);
            vung.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            vung.AxisX.LabelStyle.ForeColor = MauChu;
            vung.AxisY.Enabled = AxisEnabled.False;             // giá trị ghi ngay đầu thanh nên ẩn trục số
            vung.AxisY.MajorGrid.Enabled = false;

            // ── dãy thanh ──
            day.Points.Clear();
            day.ChartType = SeriesChartType.Bar;
            day.IsValueShownAsLabel = true;
            day.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            day.LabelForeColor = MauChu;
            day["PointWidth"] = "0.5";

            int i = 0;
            if (items != null)
            {
                foreach (VnaiBarItem it in items)
                {
                    string chu = ChuGiaTri(it);
                    int vt = day.Points.AddXY(it.Label ?? string.Empty, it.Value);
                    DataPoint p = day.Points[vt];
                    p.Color = MauThanh[i % MauThanh.Length];
                    p.Label = chu;
                    p.ToolTip = (it.Label ?? string.Empty) + ": " + chu;
                    i++;
                }
            }

            // ── chưa có dữ liệu ──
            bool coDuLieu = i > 0;
            vung.Visible = coDuLieu;
            if (!coDuLieu)
            {
                Title t = new Title(chuTrong, Docking.Top, new Font("Segoe UI", 10F), MauChuPhu);
                t.Position = new ElementPosition(0, 42, 100, 16);
                chart.Titles.Add(t);
            }
        }

        /// <summary>Chữ ghi ở đầu thanh: ValueText nếu có, ngược lại là số kèm ghi chú (nếu có).</summary>
        private static string ChuGiaTri(VnaiBarItem it)
        {
            if (!string.IsNullOrEmpty(it.ValueText)) return it.ValueText;
            string so = it.Value.ToString();
            return string.IsNullOrEmpty(it.Note) ? so : so + "  ·  " + it.Note;
        }
    }
}
