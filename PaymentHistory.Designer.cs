namespace AmigosGymProject
{
    partial class PaymentHistory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PaymentHistory));
            this.DGV_paymentHistory = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.label_Title = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_Fullname = new System.Windows.Forms.Label();
            this.lbl_JoinedAt = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbl_Lastpayment = new System.Windows.Forms.Label();
            this.lbl_Nextpayment = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lbl_ID = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lbl_daysLeftToNextPayment = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_paymentHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // DGV_paymentHistory
            // 
            this.DGV_paymentHistory.AllowUserToAddRows = false;
            this.DGV_paymentHistory.AllowUserToDeleteRows = false;
            this.DGV_paymentHistory.AllowUserToResizeColumns = false;
            this.DGV_paymentHistory.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.DGV_paymentHistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DGV_paymentHistory.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_paymentHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DGV_paymentHistory.ColumnHeadersHeight = 30;
            this.DGV_paymentHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGV_paymentHistory.DefaultCellStyle = dataGridViewCellStyle3;
            this.DGV_paymentHistory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DGV_paymentHistory.Location = new System.Drawing.Point(648, 208);
            this.DGV_paymentHistory.MultiSelect = false;
            this.DGV_paymentHistory.Name = "DGV_paymentHistory";
            this.DGV_paymentHistory.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_paymentHistory.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.DGV_paymentHistory.RowHeadersVisible = false;
            this.DGV_paymentHistory.RowHeadersWidth = 62;
            this.DGV_paymentHistory.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.DGV_paymentHistory.RowTemplate.Height = 28;
            this.DGV_paymentHistory.Size = new System.Drawing.Size(829, 461);
            this.DGV_paymentHistory.TabIndex = 30;
            this.DGV_paymentHistory.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.DGV_paymentHistory.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.DGV_paymentHistory.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.DGV_paymentHistory.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.DGV_paymentHistory.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.DGV_paymentHistory.ThemeStyle.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.DGV_paymentHistory.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DGV_paymentHistory.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.DGV_paymentHistory.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DGV_paymentHistory.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DGV_paymentHistory.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.DGV_paymentHistory.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DGV_paymentHistory.ThemeStyle.HeaderStyle.Height = 30;
            this.DGV_paymentHistory.ThemeStyle.ReadOnly = true;
            this.DGV_paymentHistory.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.DGV_paymentHistory.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DGV_paymentHistory.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DGV_paymentHistory.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DGV_paymentHistory.ThemeStyle.RowsStyle.Height = 28;
            this.DGV_paymentHistory.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DGV_paymentHistory.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BorderRadius = 30;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClose.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Image = global::AmigosGymProject.Properties.Resources.Log;
            this.btnClose.ImageSize = new System.Drawing.Size(50, 50);
            this.btnClose.Location = new System.Drawing.Point(1446, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(62, 58);
            this.btnClose.TabIndex = 32;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label_Title
            // 
            this.label_Title.BackColor = System.Drawing.Color.Transparent;
            this.label_Title.Font = new System.Drawing.Font("Bookman Old Style", 26F, System.Drawing.FontStyle.Bold);
            this.label_Title.ForeColor = System.Drawing.Color.White;
            this.label_Title.Location = new System.Drawing.Point(37, 9);
            this.label_Title.Name = "label_Title";
            this.label_Title.Size = new System.Drawing.Size(1399, 79);
            this.label_Title.TabIndex = 31;
            this.label_Title.Text = "Amigos Gym";
            this.label_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(1288, 155);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 50);
            this.label1.TabIndex = 33;
            this.label1.Text = "سجلات الدفع";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(430, 280);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(197, 50);
            this.label2.TabIndex = 34;
            this.label2.Text = " :الاسم الكامل  ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Fullname
            // 
            this.lbl_Fullname.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Fullname.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Fullname.ForeColor = System.Drawing.Color.White;
            this.lbl_Fullname.Location = new System.Drawing.Point(12, 280);
            this.lbl_Fullname.Name = "lbl_Fullname";
            this.lbl_Fullname.Size = new System.Drawing.Size(401, 50);
            this.lbl_Fullname.TabIndex = 35;
            this.lbl_Fullname.Text = " ........................";
            this.lbl_Fullname.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_JoinedAt
            // 
            this.lbl_JoinedAt.BackColor = System.Drawing.Color.Transparent;
            this.lbl_JoinedAt.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_JoinedAt.ForeColor = System.Drawing.Color.White;
            this.lbl_JoinedAt.Location = new System.Drawing.Point(12, 350);
            this.lbl_JoinedAt.Name = "lbl_JoinedAt";
            this.lbl_JoinedAt.Size = new System.Drawing.Size(401, 50);
            this.lbl_JoinedAt.TabIndex = 37;
            this.lbl_JoinedAt.Text = " ........................";
            this.lbl_JoinedAt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(389, 350);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(238, 50);
            this.label5.TabIndex = 36;
            this.label5.Text = "  :تاريخ الانضمام";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(410, 429);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(221, 50);
            this.label6.TabIndex = 38;
            this.label6.Text = " :الدفعة الأخيرة";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Lastpayment
            // 
            this.lbl_Lastpayment.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Lastpayment.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Lastpayment.ForeColor = System.Drawing.Color.White;
            this.lbl_Lastpayment.Location = new System.Drawing.Point(20, 429);
            this.lbl_Lastpayment.Name = "lbl_Lastpayment";
            this.lbl_Lastpayment.Size = new System.Drawing.Size(393, 50);
            this.lbl_Lastpayment.TabIndex = 39;
            this.lbl_Lastpayment.Text = " ........................";
            this.lbl_Lastpayment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Nextpayment
            // 
            this.lbl_Nextpayment.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Nextpayment.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Nextpayment.ForeColor = System.Drawing.Color.White;
            this.lbl_Nextpayment.Location = new System.Drawing.Point(12, 494);
            this.lbl_Nextpayment.Name = "lbl_Nextpayment";
            this.lbl_Nextpayment.Size = new System.Drawing.Size(393, 50);
            this.lbl_Nextpayment.TabIndex = 41;
            this.lbl_Nextpayment.Text = " ........................";
            this.lbl_Nextpayment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(393, 494);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(238, 50);
            this.label9.TabIndex = 40;
            this.label9.Text = "  :الدفعة المُقبلة";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_ID
            // 
            this.lbl_ID.BackColor = System.Drawing.Color.Transparent;
            this.lbl_ID.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ID.ForeColor = System.Drawing.Color.White;
            this.lbl_ID.Location = new System.Drawing.Point(4, 208);
            this.lbl_ID.Name = "lbl_ID";
            this.lbl_ID.Size = new System.Drawing.Size(401, 50);
            this.lbl_ID.TabIndex = 43;
            this.lbl_ID.Text = " ........................";
            this.lbl_ID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(411, 208);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(222, 50);
            this.label11.TabIndex = 42;
            this.label11.Text = "  :رقم التعريف";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_daysLeftToNextPayment
            // 
            this.lbl_daysLeftToNextPayment.BackColor = System.Drawing.Color.Transparent;
            this.lbl_daysLeftToNextPayment.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_daysLeftToNextPayment.ForeColor = System.Drawing.Color.White;
            this.lbl_daysLeftToNextPayment.Location = new System.Drawing.Point(12, 567);
            this.lbl_daysLeftToNextPayment.Name = "lbl_daysLeftToNextPayment";
            this.lbl_daysLeftToNextPayment.Size = new System.Drawing.Size(353, 50);
            this.lbl_daysLeftToNextPayment.TabIndex = 45;
            this.lbl_daysLeftToNextPayment.Text = " ........................";
            this.lbl_daysLeftToNextPayment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(338, 567);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(297, 50);
            this.label4.TabIndex = 44;
            this.label4.Text = "  :متبقي للدفع القادم";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PaymentHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1521, 716);
            this.Controls.Add(this.lbl_daysLeftToNextPayment);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbl_ID);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.lbl_Nextpayment);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lbl_Lastpayment);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lbl_JoinedAt);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lbl_Fullname);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label_Title);
            this.Controls.Add(this.DGV_paymentHistory);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PaymentHistory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Amigos Gym";
            this.Load += new System.EventHandler(this.PaymentHistory_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_paymentHistory)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView DGV_paymentHistory;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private System.Windows.Forms.Label label_Title;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_Fullname;
        private System.Windows.Forms.Label lbl_JoinedAt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbl_Lastpayment;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbl_ID;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lbl_Nextpayment;
        private System.Windows.Forms.Label lbl_daysLeftToNextPayment;
        private System.Windows.Forms.Label label4;
    }
}