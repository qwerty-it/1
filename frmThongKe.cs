using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeManager
{
    public partial class frmThongKe : Form
    {
        DataContext db = new DataContext();
        public frmThongKe()
        {
            InitializeComponent();
        }
        private void frmThongKe_Load(object sender, EventArgs e)
        {
            dgvData.AutoGenerateColumns = false;
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpTo.Value = DateTime.Now;
            LoadChart();
        }
        private void LoadChart()
        {
            var from = dtpFrom.Value.Date;
            var to = dtpTo.Value.Date.AddDays(1);
            var data = db.HoaDons
                .Where(h => h.TrangThai == "Đã thanh toán" && h.NgayLap >= from && h.NgayLap < to)
                .GroupBy(h => DbFunctions.TruncateTime(h.NgayLap))
                .Select(g => new { Ngay = (DateTime)g.Key, DoanhThu = g.Sum(h => h.ThanhTien) })
                .ToList();
            dgvData.DataSource = data;
            chartRevenue.Series.Clear();
            var series = chartRevenue.Series.Add("Doanh thu");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            foreach (var item in data)
                series.Points.AddXY(item.Ngay.ToString("dd/MM"), item.DoanhThu);
            lblTotal.Text = "Tổng: " + data.Sum(d => d.DoanhThu).ToString("N0") + " VNĐ";
        }
        private void btnApply_Click(object sender, EventArgs e) { LoadChart(); }
        private void btnExit_Click(object sender, EventArgs e) { Close(); }
    }
}