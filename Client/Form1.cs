using Client.Networking;
using Client.Networking;
using Client.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client
{
    public partial class Form1 : Form
    {
        private ApiService api;
        private TcpClientService tcp;

        public Form1()
        {
            InitializeComponent();

            tcp = new TcpClientService();
            api = new ApiService(tcp);

            // events
            this.Load += Form1_Load;
            btnConnect.Click += btnConnect_Click;
            btnLogin.Click += btnLogin_Click;
            btnLoadRooms.Click += btnLoadRooms_Click;
            btnLoadSlots.Click += btnLoadSlots_Click;
            btnBook.Click += btnBook_Click;

            gridSlots.RowPrePaint += gridSlots_RowPrePaint;
        }

        // ================= INIT =================
        private void Form1_Load(object sender, EventArgs e)
        {
            comboRoom.Enabled = false;

            gridSlots.Columns.Clear();

            gridSlots.Columns.Add("colId", "ID Ca");
            gridSlots.Columns.Add("colRoom", "Phòng");
            gridSlots.Columns.Add("colDate", "Ngày");
            gridSlots.Columns.Add("colStart", "Giờ bắt đầu");
            gridSlots.Columns.Add("colEnd", "Giờ kết thúc");
            gridSlots.Columns.Add("colStatus", "Trạng thái");

            Log("App started");
        }

        // ================= LOG =================
        private void Log(string message)
        {
            textBox1.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\r\n");
            textBox1.SelectionStart = textBox1.Text.Length;
            textBox1.ScrollToCaret();
        }

        // ================= CONNECT =================
        private async void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                string ip = txtIP.Text;
                int port = int.Parse(txtPort.Text);

                Log($"Đang kết nối {ip}:{port}...");

                await tcp.Connect(ip, port);

                Log("Kết nối thành công");
            }
            catch (Exception ex)
            {
                Log("Lỗi kết nối: " + ex.Message);
            }
        }

        // ================= LOGIN =================
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                Log("Thiếu số điện thoại");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                Log("Thiếu tên");
                return;
            }

            try
            {
                var res = await api.Login(txtPhone.Text, txtName.Text);
                Log("Đăng nhập thành công");
            }
            catch (Exception ex)
            {
                Log("Lỗi login: " + ex.Message);
            }
        }

        // ================= LOAD ROOMS =================
        private async void btnLoadRooms_Click(object sender, EventArgs e)
        {
            try
            {
                var res = await api.GetRooms();
                var rooms = JsonSerializer.Deserialize<List<Room>>(res.Payload);

                comboRoom.DataSource = rooms;
                comboRoom.DisplayMember = "Name";
                comboRoom.ValueMember = "RoomId";

                comboRoom.Enabled = true;

                Log("Đã tải danh sách phòng");
            }
            catch (Exception ex)
            {
                Log("Lỗi load phòng: " + ex.Message);
            }
        }

        // ================= LOAD SLOTS =================
        private async void btnLoadSlots_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboRoom.SelectedValue == null)
                {
                    Log("Chưa chọn phòng");
                    return;
                }

                string roomId = comboRoom.SelectedValue.ToString();
                string date = datePicker.Value.ToString("yyyy-MM-dd");

                Log($"GUI ROOM={roomId}, DATE={date}");
                Log("Đang gửi GetSlots...");

                var res = await api.GetSlots(roomId, date);

                if (res == null)
                {
                    Log("GetSlots: server không trả dữ liệu");
                    return;
                }

                Log("GetSlots response type: " + res.Type);
                Log("GetSlots payload: " + res.Payload);

                var slots = JsonSerializer.Deserialize<List<SlotResponse>>(res.Payload);

                gridSlots.Rows.Clear();

                if (slots == null || slots.Count == 0)
                {
                    Log("Không có ca nào");
                    return;
                }

                foreach (var item in slots)
                {
                    int i = gridSlots.Rows.Add();

                    gridSlots.Rows[i].Cells[0].Value = item.Slot.SlotId;
                    gridSlots.Rows[i].Cells[1].Value = roomId;
                    gridSlots.Rows[i].Cells[2].Value = date;
                    gridSlots.Rows[i].Cells[3].Value = item.Slot.StartTime;
                    gridSlots.Rows[i].Cells[4].Value = item.Slot.EndTime;
                    gridSlots.Rows[i].Cells[5].Value = item.IsBooked ? "Đã đặt" : "Trống";
                }

                Log($"Đã tải ca trống: {slots.Count} dòng");
            }
            catch (Exception ex)
            {
                Log("Lỗi load slot: " + ex.Message);
            }
        }

        // ================= BOOK =================
        private async void btnBook_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridSlots.CurrentRow == null)
                {
                    Log("Chưa chọn ca");
                    return;
                }

                var row = gridSlots.CurrentRow;

                var slotId = row.Cells["colId"].Value.ToString();
                var roomId = comboRoom.SelectedValue.ToString();
                var date = datePicker.Value.ToString("yyyy-MM-dd");

                var res = await api.Book(roomId, slotId, date);

                Log("Đặt ca thành công");

                // reload lại
                btnLoadSlots_Click(null, null);
            }
            catch (Exception ex)
            {
                Log("Lỗi đặt ca: " + ex.Message);
            }
        }

        // ================= COLOR =================
        private void gridSlots_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = gridSlots.Rows[e.RowIndex];
            var status = row.Cells["colStatus"].Value?.ToString();

            if (status == "Trống")
                row.Cells["colStatus"].Style.ForeColor = Color.Green;

            if (status == "Đã đặt")
                row.Cells["colStatus"].Style.ForeColor = Color.Blue;
        }
    }

    // ================= MODEL =================
    public class Room
    {
        public string RoomId { get; set; }
        public string Name { get; set; }
    }

    public class TimeSlot
    {
        public string SlotId { get; set; }
        public string RoomName { get; set; }
        public string Date { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Status { get; set; }
    }

    public class SlotResponse
    {
        public TimeSlot Slot { get; set; }
        public bool IsBooked { get; set; }
        public string BookedBy { get; set; }
    }
}