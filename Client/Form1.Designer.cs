namespace Client
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabConnect = new TabPage();
            btnLoadRooms = new Button();
            comboRoom = new ComboBox();
            label5 = new Label();
            btnLogin = new Button();
            txtName = new TextBox();
            label4 = new Label();
            txtPhone = new TextBox();
            label3 = new Label();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            btnConnect = new Button();
            txtPort = new TextBox();
            label2 = new Label();
            txtIP = new TextBox();
            label1 = new Label();
            tabBooking = new TabPage();
            btnBook = new Button();
            btnLoadSlots = new Button();
            label6 = new Label();
            datePicker = new DateTimePicker();
            label7 = new Label();
            textBox1 = new TextBox();
            gridSlots = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            tabControl1.SuspendLayout();
            tabConnect.SuspendLayout();
            statusStrip1.SuspendLayout();
            tabBooking.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSlots).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabConnect);
            tabControl1.Controls.Add(tabBooking);
            tabControl1.Location = new Point(-3, 2);
            tabControl1.Margin = new Padding(4, 5, 4, 5);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1390, 657);
            tabControl1.TabIndex = 0;
            // 
            // tabConnect
            // 
            tabConnect.Controls.Add(btnLoadRooms);
            tabConnect.Controls.Add(comboRoom);
            tabConnect.Controls.Add(label5);
            tabConnect.Controls.Add(btnLogin);
            tabConnect.Controls.Add(txtName);
            tabConnect.Controls.Add(label4);
            tabConnect.Controls.Add(txtPhone);
            tabConnect.Controls.Add(label3);
            tabConnect.Controls.Add(statusStrip1);
            tabConnect.Controls.Add(btnConnect);
            tabConnect.Controls.Add(txtPort);
            tabConnect.Controls.Add(label2);
            tabConnect.Controls.Add(txtIP);
            tabConnect.Controls.Add(label1);
            tabConnect.Location = new Point(4, 34);
            tabConnect.Margin = new Padding(4, 5, 4, 5);
            tabConnect.Name = "tabConnect";
            tabConnect.Padding = new Padding(4, 5, 4, 5);
            tabConnect.Size = new Size(1382, 619);
            tabConnect.TabIndex = 0;
            tabConnect.Text = "Kết nối";
            tabConnect.UseVisualStyleBackColor = true;
            // 
            // btnLoadRooms
            // 
            btnLoadRooms.Location = new Point(987, 298);
            btnLoadRooms.Margin = new Padding(4, 5, 4, 5);
            btnLoadRooms.Name = "btnLoadRooms";
            btnLoadRooms.Size = new Size(266, 83);
            btnLoadRooms.TabIndex = 13;
            btnLoadRooms.Text = "Tải danh sách phòng";
            btnLoadRooms.UseVisualStyleBackColor = true;
            // 
            // comboRoom
            // 
            comboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            comboRoom.FormattingEnabled = true;
            comboRoom.Location = new Point(1063, 88);
            comboRoom.Margin = new Padding(4, 5, 4, 5);
            comboRoom.Name = "comboRoom";
            comboRoom.Size = new Size(203, 33);
            comboRoom.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(954, 102);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(64, 25);
            label5.TabIndex = 11;
            label5.Text = "Phòng";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(610, 305);
            btnLogin.Margin = new Padding(4, 5, 4, 5);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(166, 77);
            btnLogin.TabIndex = 10;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // txtName
            // 
            txtName.Location = new Point(610, 132);
            txtName.Margin = new Padding(4, 5, 4, 5);
            txtName.Name = "txtName";
            txtName.Size = new Size(233, 31);
            txtName.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(484, 140);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(59, 25);
            label4.TabIndex = 8;
            label4.Text = "Name";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(610, 50);
            txtPhone.Margin = new Padding(4, 5, 4, 5);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(233, 31);
            txtPhone.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(484, 55);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(62, 25);
            label3.TabIndex = 6;
            label3.Text = "Phone";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip1.Location = new Point(4, 582);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 20, 0);
            statusStrip1.Size = new Size(1374, 32);
            statusStrip1.TabIndex = 5;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(112, 25);
            lblStatus.Text = "Chưa kết nối";
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(104, 305);
            btnConnect.Margin = new Padding(4, 5, 4, 5);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(164, 77);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "Kết nối";
            btnConnect.UseVisualStyleBackColor = true;
            // 
            // txtPort
            // 
            txtPort.Location = new Point(190, 127);
            txtPort.Margin = new Padding(4, 5, 4, 5);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(158, 31);
            txtPort.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 132);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(44, 25);
            label2.TabIndex = 2;
            label2.Text = "Port";
            // 
            // txtIP
            // 
            txtIP.Location = new Point(190, 53);
            txtIP.Margin = new Padding(4, 5, 4, 5);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(158, 31);
            txtIP.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 55);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(81, 25);
            label1.TabIndex = 0;
            label1.Text = "IP Server";
            // 
            // tabBooking
            // 
            tabBooking.Controls.Add(btnBook);
            tabBooking.Controls.Add(btnLoadSlots);
            tabBooking.Controls.Add(label6);
            tabBooking.Controls.Add(datePicker);
            tabBooking.Controls.Add(label7);
            tabBooking.Controls.Add(textBox1);
            tabBooking.Controls.Add(gridSlots);
            tabBooking.Location = new Point(4, 34);
            tabBooking.Margin = new Padding(4, 5, 4, 5);
            tabBooking.Name = "tabBooking";
            tabBooking.Padding = new Padding(4, 5, 4, 5);
            tabBooking.Size = new Size(1382, 619);
            tabBooking.TabIndex = 1;
            tabBooking.Text = "Đặt lịch";
            tabBooking.UseVisualStyleBackColor = true;
            // 
            // btnBook
            // 
            btnBook.Location = new Point(276, 490);
            btnBook.Margin = new Padding(4, 5, 4, 5);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(286, 80);
            btnBook.TabIndex = 21;
            btnBook.Text = "Đặt ca";
            btnBook.UseVisualStyleBackColor = true;
            // 
            // btnLoadSlots
            // 
            btnLoadSlots.Location = new Point(631, 38);
            btnLoadSlots.Margin = new Padding(4, 5, 4, 5);
            btnLoadSlots.Name = "btnLoadSlots";
            btnLoadSlots.Size = new Size(180, 38);
            btnLoadSlots.TabIndex = 20;
            btnLoadSlots.Text = "Tải ca trống";
            btnLoadSlots.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(70, 48);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(58, 25);
            label6.TabIndex = 19;
            label6.Text = "Ngày:";
            // 
            // datePicker
            // 
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.Location = new Point(194, 38);
            datePicker.Margin = new Padding(4, 5, 4, 5);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(284, 31);
            datePicker.TabIndex = 18;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(977, 102);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(73, 25);
            label7.TabIndex = 17;
            label7.Text = "Nhật ký";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(977, 140);
            textBox1.Margin = new Padding(4, 5, 4, 5);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(391, 317);
            textBox1.TabIndex = 16;
            // 
            // gridSlots
            // 
            gridSlots.AllowUserToAddRows = false;
            gridSlots.AllowUserToDeleteRows = false;
            gridSlots.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridSlots.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridSlots.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6 });
            gridSlots.Location = new Point(14, 102);
            gridSlots.Margin = new Padding(4, 5, 4, 5);
            gridSlots.MultiSelect = false;
            gridSlots.Name = "gridSlots";
            gridSlots.ReadOnly = true;
            gridSlots.RowHeadersWidth = 62;
            gridSlots.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridSlots.Size = new Size(920, 358);
            gridSlots.TabIndex = 15;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "ID Ca";
            dataGridViewTextBoxColumn1.MinimumWidth = 8;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Phòng";
            dataGridViewTextBoxColumn2.MinimumWidth = 8;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Ngày";
            dataGridViewTextBoxColumn3.MinimumWidth = 8;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Giờ bắt đầu";
            dataGridViewTextBoxColumn4.MinimumWidth = 8;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Giờ kết thúc";
            dataGridViewTextBoxColumn5.MinimumWidth = 8;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Trạng thái";
            dataGridViewTextBoxColumn6.MinimumWidth = 8;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1505, 690);
            Controls.Add(tabControl1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabConnect.ResumeLayout(false);
            tabConnect.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tabBooking.ResumeLayout(false);
            tabBooking.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridSlots).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabConnect;
        private TabPage tabBooking;
        private TextBox txtIP;
        private Label label1;
        private Button btnConnect;
        private TextBox txtPort;
        private Label label2;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private TextBox txtName;
        private Label label4;
        private TextBox txtPhone;
        private Label label3;
        private Button btnLoadRooms;
        private ComboBox comboRoom;
        private Label label5;
        private Button btnLogin;
        private Label label7;
        private TextBox textBox1;
        private DataGridView gridSlots;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private Button btnBook;
        private Button btnLoadSlots;
        private Label label6;
        private DateTimePicker datePicker;
    }
}
